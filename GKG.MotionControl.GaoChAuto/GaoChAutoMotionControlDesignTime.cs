using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using GF_Gereric;
using Griffins.ImeIOT.Generic;
using Griffins.ImeIOT.Generic.ElectronicControl;
using Griffins.ImeIOT.Generic.MotionControl;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace GKG.ElectronicControl
{
    internal sealed class GaoChAutoMotionControlDesignTime : IMotionControlDesignTime
    {
        IMotionCard IMotionControlDesignTime.CreateMotionCard()
        {
            return new GaoChAutoMotionCardDesignTime();
        }

        IMotionAxis IMotionControlDesignTime.CreateMotionAxis()
        {
            return new EmptyMotionAxisDesignTime();
        }
    }

    internal sealed class GaoChAutoMotionCardDesignTime : IMotionCard
    {
        private GaoChAutoMotionCardConfig _config = new();

        int IMotionCard.SupportAxisNum => _config.AxisCount;
        ChannelInfoList _analogChannelInfos = new ChannelInfoList();
        ChannelInfoList IMotionCard.AnalogChannelInfos => _analogChannelInfos;

        ChannelInfoList _stateChannelInfos = new ChannelInfoList();
        ChannelInfoList IMotionCard.StateChannelInfos => _stateChannelInfos;
        public GaoChAutoMotionCardDesignTime()
        {
            RefreshChannelList();
        }
        private void RefreshChannelList()
        {
            _analogChannelInfos.Clear();
            _stateChannelInfos.Clear();
            _analogChannelInfos = CreateChannelInfoList(_config.AnalogChannelCount);
            _stateChannelInfos = CreateChannelInfoList(_config.StateChannelCount);
        }
        private static ChannelInfoList CreateChannelInfoList(int channelCount)
        {
            ChannelInfoList channelInfos = new ChannelInfoList();
            for (ushort i = 0; i < channelCount; i++)
            {
                channelInfos.Add(new ChannelInfo
                {
                    ChannelID = MotionControlGaoChAuto.CreateChannelID(AnalogStateReadWriteMode.ReadWrite, i),
                    ReadWriteMode = AnalogStateReadWriteMode.ReadWrite
                });
                channelInfos.Add(new ChannelInfo
                {
                    ChannelID = MotionControlGaoChAuto.CreateChannelID(AnalogStateReadWriteMode.ReadOnly, i),
                    ReadWriteMode = AnalogStateReadWriteMode.ReadOnly
                });
            }
            return channelInfos;
        }
        byte[] IMotionCard.GetConfigInfo()
        {
            return JsonObjConvert.ToJSonBytes(_config);
        }

        void IMotionCard.SetConfigInfo(byte[] data)
        {
            if (data == null || data.Length == 0)
            {
                _config = new GaoChAutoMotionCardConfig();
                RefreshChannelList();
                return;
            }

            try
            {
                _config = JsonObjConvert.FromJSonBytes<GaoChAutoMotionCardConfig>(data) ?? new GaoChAutoMotionCardConfig();
                _config.Normalize();
                RefreshChannelList();
            }
            catch
            {
                _config = new GaoChAutoMotionCardConfig();
                RefreshChannelList();
            }
        }

        async Task<bool> IMotionCard.Edit(object owner)
        {
            var viewModel = new GaoChAutoMotionCardConfigViewModel(_config);
            var window = new GaoChAutoMotionCardConfigWindow
            {
                DataContext = viewModel
            };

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
        byte[] IMotionAxis.GetConfigInfo()
        {
            return [];
        }

        void IMotionAxis.SetConfigInfo(byte[] data)
        {
        }

        Task IMotionAxis.Edit(object owner)
        {
            return Task.CompletedTask;
        }
    }

    internal sealed class GaoChAutoMotionCardConfigViewModel : INotifyPropertyChanged
    {
        private int _axisCount;
        private int _analogChannelCount;
        private int _stateChannelCount;

        public GaoChAutoMotionCardConfigViewModel(GaoChAutoMotionCardConfig config)
        {
            _axisCount = config.AxisCount;
            _analogChannelCount = config.AnalogChannelCount;
            _stateChannelCount = config.StateChannelCount;

            ConfirmCommand = new RelayCommand(CloseWithConfirm);
            CancelCommand = new RelayCommand(CloseWithCancel);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public int AxisCount
        {
            get => _axisCount;
            set => SetField(ref _axisCount, value < 0 ? 0 : value);
        }

        public int AnalogChannelCount
        {
            get => _analogChannelCount;
            set => SetField(ref _analogChannelCount, value < 0 ? 0 : value);
        }

        public int StateChannelCount
        {
            get => _stateChannelCount;
            set => SetField(ref _stateChannelCount, value < 0 ? 0 : value);
        }

        public ICommand ConfirmCommand { get; }

        public ICommand CancelCommand { get; }

        public GaoChAutoMotionCardConfig ToConfig()
        {
            return new GaoChAutoMotionCardConfig
            {
                AxisCount = AxisCount,
                AnalogChannelCount = AnalogChannelCount,
                StateChannelCount = StateChannelCount
            };
        }

        private void CloseWithConfirm(object? parameter)
        {
            if (parameter is Window window)
            {
                window.Close(true);
            }
        }

        private void CloseWithCancel(object? parameter)
        {
            if (parameter is Window window)
            {
                window.Close(false);
            }
        }

        private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value))
            {
                return;
            }

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    internal sealed class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;

        public RelayCommand(Action<object?> execute)
        {
            _execute = execute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            _execute(parameter);
        }
    }

    internal sealed class GaoChAutoMotionCardConfig
    {
        public int AxisCount { get; set; } = 8;

        public int AnalogChannelCount { get; set; } = 32;

        public int StateChannelCount { get; set; } = 32;

        public void Normalize()
        {
            if (AxisCount < 0)
            {
                AxisCount = 0;
            }

            if (AnalogChannelCount < 0)
            {
                AnalogChannelCount = 0;
            }

            if (StateChannelCount < 0)
            {
                StateChannelCount = 0;
            }
        }
    }
}
