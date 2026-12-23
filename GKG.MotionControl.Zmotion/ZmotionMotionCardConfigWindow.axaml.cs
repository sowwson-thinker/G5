using Avalonia.Markup.Xaml;
using Griffins.DesighSystemControl.Controls;

namespace GKG.ElectronicControl
{
    public partial class ZmotionMotionCardConfigWindow : GfWindow
    {
        public ZmotionMotionCardConfigWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
