using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace GKG.ElectronicControl.Leadshine
{
    public partial class LeadshineAxisAdvancedWindow : Window
    {
        public LeadshineAxisAdvancedWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private void Confirm_Click(object? sender, RoutedEventArgs e) => Close(true);

        private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
    }
}
