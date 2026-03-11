using System.Windows;
using MEPDemo.Models;
using MEPDemo.ViewModels;

namespace MEPDemo.Views
{
    /// <summary>
    /// WPF Window de hien thi thong ke MEP dep mat
    /// </summary>
    public partial class StatisticsWindow : Window
    {
        public StatisticsViewModel ViewModel { get; private set; }

        public StatisticsWindow(MEPStatistics statistics)
        {
            InitializeComponent();
            ViewModel = new StatisticsViewModel(statistics);
            DataContext = ViewModel;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
