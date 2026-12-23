using Avalonia.Markup.Xaml;
using Griffins.DesighSystemControl.Controls;

namespace GKG.ElectronicControl.Leadshine
{
    public partial class LeadshineMotionCardConfigWindow : GfWindow
    {
        public LeadshineMotionCardConfigWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
