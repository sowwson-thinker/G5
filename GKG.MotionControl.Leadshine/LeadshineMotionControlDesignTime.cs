using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using GF_Gereric;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.ElectronicControl;
using Griffins.ImeIOT.Generic.MotionControl;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace GKG.ElectronicControl.Leadshine
{
    internal sealed class LeadshineMotionControlDesignTime : IMotionControlDesignTime
    {
        IMotionCard IMotionControlDesignTime.CreateMotionCard() => new LeadshineMotionCardDesignTime();

        IMotionAxis IMotionControlDesignTime.CreateMotionAxis() => new LeadshineAxisAdvancedDesignTime();
    }

    internal sealed class LeadshineMotionCardDesignTime : IMotionCard
    {
        private LeadshineMotionCardConfig _config = new();

        private ChannelInfoList _analogChannelInfos = new();
        private ChannelInfoList _stateChannelInfos = new();

        public LeadshineMotionCardDesignTime()
        {
            RefreshChannelList();
        }

        int IMotionCard.SupportAxisNum => _config.AxisCount;
        ChannelInfoList IMotionCard.AnalogChannelInfos => _analogChannelInfos;
        ChannelInfoList IMotionCard.StateChannelInfos => _stateChannelInfos;

        private void RefreshChannelList()
        {
            _config.Normalize();
            _analogChannelInfos = new ChannelInfoList();
            _stateChannelInfos = new ChannelInfoList();

            for (ushort i = 0; i < _config.LocalInputCount; i++)
            {
                _stateChannelInfos.Add(new ChannelInfo
                {
                    ChannelID = LeadshineChannelMap.CreateLocalChannelId(AnalogStateReadWriteMode.ReadOnly, i),
                    ReadWriteMode = AnalogStateReadWriteMode.ReadOnly
                });
            }
            for (ushort i = 0; i < _config.LocalOutputCount; i++)
            {
                _stateChannelInfos.Add(new ChannelInfo
                {
                    ChannelID = LeadshineChannelMap.CreateLocalChannelId(AnalogStateReadWriteMode.ReadWrite, i),
                    ReadWriteMode = AnalogStateReadWriteMode.ReadWrite
                });
            }
            for (int node = 1; node <= _config.CanNodeCount; node++)
            {
                for (int bit = 0; bit < 16; bit++)
                {
                    _stateChannelInfos.Add(new ChannelInfo
                    {
                        ChannelID = LeadshineChannelMap.CreateCanChannelId(node, true, bit),
                        ReadWriteMode = AnalogStateReadWriteMode.ReadOnly
                    });
                }
                for (int bit = 0; bit < 16; bit++)
                {
                    _stateChannelInfos.Add(new ChannelInfo
                    {
                        ChannelID = LeadshineChannelMap.CreateCanChannelId(node, false, bit),
                        ReadWriteMode = AnalogStateReadWriteMode.ReadWrite
                    });
                }
            }
            for (int ch = 0; ch < _config.AnalogChannelCount; ch++)
            {
                _analogChannelInfos.Add(new ChannelInfo
                {
                    ChannelID = LeadshineChannelMap.CreateAnalogChannelId(ch),
                    ReadWriteMode = AnalogStateReadWriteMode.ReadOnly
                });
            }
        }

        byte[] IMotionCard.GetConfigInfo() => JsonObjConvert.ToJSonBytes(_config);

        void IMotionCard.SetConfigInfo(byte[] data)
        {
            if (data == null || data.Length == 0)
            {
                _config = new LeadshineMotionCardConfig();
                RefreshChannelList();
                return;
            }
            try
            {
                _config = JsonObjConvert.FromJSonBytes<LeadshineMotionCardConfig>(data) ?? new LeadshineMotionCardConfig();
                RefreshChannelList();
            }
            catch
            {
                _config = new LeadshineMotionCardConfig();
                RefreshChannelList();
            }
        }

        async Task<bool> IMotionCard.Edit(object owner)
        {
            var viewModel = new LeadshineMotionCardConfigViewModel(_config);
            var window = new LeadshineMotionCardConfigWindow { DataContext = viewModel };

            var ownerWindow = owner as Window;
            ownerWindow ??= (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;
            if (ownerWindow == null)
            {
                return false;
            }

            bool result = await window.ShowDialog<bool>(ownerWindow);
            if (result)
            {
                _config = viewModel.ToConfig();
                RefreshChannelList();
            }
            return result;
        }
    }

    internal sealed class EmptyMotionAxisDesignTime : IMotionAxis
    {
        byte[] IMotionAxis.GetConfigInfo() => System.Array.Empty<byte>();
        void IMotionAxis.SetConfigInfo(byte[] data) { }
        Task IMotionAxis.Edit(object owner) => Task.CompletedTask;
    }

    internal sealed class LeadshineMotionCardConfigViewModel : INotifyPropertyChanged
    {
        private readonly LeadshineMotionCardConfig _source;
        private int _cardNo;
        private int _axisCount;
        private int _localInputCount;
        private int _localOutputCount;
        private int _canNodeCount;
        private int _analogChannelCount;
        private int _analogNodeId;
        private LeadshineAxisConfig? _selectedAxis;
        private double _importPulsePerMm = 100;
        private string _importStatus = string.Empty;

        public LeadshineMotionCardConfigViewModel(LeadshineMotionCardConfig config)
        {
            _source = config ?? new LeadshineMotionCardConfig();
            _source.Normalize();
            _cardNo = _source.CardNo;
            _axisCount = _source.AxisCount;
            _localInputCount = _source.LocalInputCount;
            _localOutputCount = _source.LocalOutputCount;
            _canNodeCount = _source.CanNodeCount;
            _analogChannelCount = _source.AnalogChannelCount;
            _analogNodeId = _source.AnalogNodeId;

            Axes = new ObservableCollection<LeadshineAxisConfig>();
            foreach (LeadshineAxisConfig axis in _source.Axes) Axes.Add(axis.Clone());
            _selectedAxis = Axes.FirstOrDefault();

            ConfirmCommand = new RelayCommand(p => (p as Window)?.Close(true));
            CancelCommand = new RelayCommand(p => (p as Window)?.Close(false));
            ImportCommand = new RelayCommand(p => _ = ImportFromIniAsync(p as Window));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<LeadshineAxisConfig> Axes { get; }

        public int CardNo { get => _cardNo; set => SetField(ref _cardNo, value < 0 ? 0 : value); }
        public int LocalInputCount { get => _localInputCount; set => SetField(ref _localInputCount, value < 0 ? 0 : value); }
        public int LocalOutputCount { get => _localOutputCount; set => SetField(ref _localOutputCount, value < 0 ? 0 : value); }
        public int CanNodeCount { get => _canNodeCount; set => SetField(ref _canNodeCount, value < 0 ? 0 : value); }
        public int AnalogChannelCount { get => _analogChannelCount; set => SetField(ref _analogChannelCount, value < 0 ? 0 : value); }
        public int AnalogNodeId { get => _analogNodeId; set => SetField(ref _analogNodeId, value < 0 ? 0 : value); }

        public int AxisCount
        {
            get => _axisCount;
            set
            {
                int count = value < 0 ? 0 : value;
                if (count == _axisCount) return;
                _axisCount = count;
                ResizeAxes(count);
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AxisCount)));
            }
        }

        public LeadshineAxisConfig? SelectedAxis
        {
            get => _selectedAxis;
            set => SetField(ref _selectedAxis, value);
        }

        /// <summary>旧 ini 导入时使用的脉冲数/毫米（旧 Motor 的 SpeedRatio，现场 100）。</summary>
        public double ImportPulsePerMm
        {
            get => _importPulsePerMm;
            set => SetField(ref _importPulsePerMm, value > 0 ? value : 100);
        }

        public string ImportStatus
        {
            get => _importStatus;
            set => SetField(ref _importStatus, value);
        }

        public ICommand ConfirmCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ImportCommand { get; }

        private async Task ImportFromIniAsync(Window? owner)
        {
            try
            {
                if (owner == null)
                {
                    ImportStatus = "无法获取配置窗口";
                    return;
                }
                TopLevel? topLevel = TopLevel.GetTopLevel(owner);
                if (topLevel?.StorageProvider == null)
                {
                    ImportStatus = "当前环境不支持文件选择";
                    return;
                }

                var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = "选择旧雷赛参数文件（Motion3C00_Card0*.ini）",
                    AllowMultiple = false,
                    FileTypeFilter = new[]
                    {
                        new FilePickerFileType("INI 参数文件") { Patterns = new[] { "*.ini" } }
                    }
                });
                if (files == null || files.Count == 0) return;

                string? path = files[0].TryGetLocalPath();
                if (string.IsNullOrWhiteSpace(path))
                {
                    ImportStatus = "仅支持本地文件";
                    return;
                }

                LeadshineMotionCardConfig imported = LeadshineParameterImporter.ImportCardConfig(path, ImportPulsePerMm);
                Axes.Clear();
                foreach (LeadshineAxisConfig axis in imported.Axes) Axes.Add(axis.Clone());
                _axisCount = Axes.Count;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AxisCount)));
                SelectedAxis = Axes.FirstOrDefault();
                ImportStatus = $"已导入 {Path.GetFileName(path)}（{Axes.Count} 轴）";
            }
            catch (Exception ex)
            {
                ImportStatus = "导入失败：" + ex.Message;
            }
        }

        private void ResizeAxes(int count)
        {
            while (Axes.Count < count)
            {
                Axes.Add(new LeadshineAxisConfig { AxisNo = Axes.Count });
            }
            while (Axes.Count > count)
            {
                Axes.RemoveAt(Axes.Count - 1);
            }
            for (int i = 0; i < Axes.Count; i++) Axes[i].AxisNo = i;
            if (SelectedAxis == null || !Axes.Contains(SelectedAxis)) SelectedAxis = Axes.FirstOrDefault();
        }

        public LeadshineMotionCardConfig ToConfig()
        {
            return new LeadshineMotionCardConfig
            {
                CardNo = CardNo,
                AxisCount = AxisCount,
                LocalInputCount = LocalInputCount,
                LocalOutputCount = LocalOutputCount,
                CanNodeCount = CanNodeCount,
                AnalogChannelCount = AnalogChannelCount,
                AnalogNodeId = AnalogNodeId,
                Axes = Axes.Select(axis => axis.Clone()).ToArray()
            };
        }

        private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value)) return;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    internal sealed class RelayCommand : ICommand
    {
        private readonly System.Action<object?> _execute;
        public RelayCommand(System.Action<object?> execute) => _execute = execute;
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => _execute(parameter);
    }
}
