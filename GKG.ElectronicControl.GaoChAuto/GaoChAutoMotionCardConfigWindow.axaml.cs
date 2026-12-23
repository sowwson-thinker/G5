using Avalonia.Markup.Xaml;
using Griffins.DesighSystemControl.Controls;

namespace GKG.ElectronicControl
{
    public partial class GaoChAutoMotionCardConfigWindow : GfWindow
    {
        public GaoChAutoMotionCardConfigWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
