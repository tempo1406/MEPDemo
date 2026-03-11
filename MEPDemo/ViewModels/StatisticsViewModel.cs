using System.ComponentModel;
using System.Runtime.CompilerServices;
using MEPDemo.Models;

namespace MEPDemo.ViewModels
{
    public class StatisticsViewModel : INotifyPropertyChanged
    {
        private MEPStatistics _statistics;

        public MEPStatistics Statistics
        {
            get => _statistics;
            set
            {
                _statistics = value;
                OnPropertyChanged();
            }
        }

        public StatisticsViewModel(MEPStatistics statistics)
        {
            Statistics = statistics;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
