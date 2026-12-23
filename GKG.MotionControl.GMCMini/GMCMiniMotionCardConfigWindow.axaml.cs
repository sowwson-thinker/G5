using Avalonia.Markup.Xaml;
using Griffins.DesighSystemControl.Controls;

namespace GKG.ElectronicControl
{
    public partial class GMCMiniMotionCardConfigWindow : GfWindow
    {
        public GMCMiniMotionCardConfigWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
