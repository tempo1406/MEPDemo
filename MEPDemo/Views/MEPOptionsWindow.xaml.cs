using System.Windows;
using MEPDemo.ViewModels;

namespace MEPDemo.Views
{
    /// <summary>
    /// WPF Window de chon cac tuy chon MEP
    /// </summary>
    public partial class MEPOptionsWindow : Window
    {
        public MEPOptionsViewModel ViewModel { get; private set; }

        public MEPOptionsWindow()
        {
            InitializeComponent();
            ViewModel = new MEPOptionsViewModel();
            DataContext = ViewModel;
        }

        private void RunButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.DialogResult = true;
            ViewModel.StatusMessage = "Dang xu ly...";
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.DialogResult = false;
            DialogResult = false;
            Close();
        }
    }
}
