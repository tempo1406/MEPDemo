using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MEPDemo.Models;

namespace MEPDemo.ViewModels
{
    public class MEPOptionsViewModel : INotifyPropertyChanged
    {
        private MEPOptions _options;
        private string _statusMessage;

        public MEPOptions Options
        {
            get => _options;
            set
            {
                _options = value;
                OnPropertyChanged();
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        public bool DialogResult { get; set; }

        public MEPOptionsViewModel()
        {
            Options = new MEPOptions();
            StatusMessage = "Chon cac tuy chon va nhan Run";
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
