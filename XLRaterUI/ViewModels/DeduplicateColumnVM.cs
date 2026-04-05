using System.Collections.ObjectModel;
using System.ComponentModel;

namespace XLRaterUI.ViewModels
{
    public class DeduplicateColumnVM : INotifyPropertyChanged
    {
        public string Name { get; }

        public bool IsNumeric { get; }

        public DeduplicateColumnVM(string name, bool isNumeric)
        {
            Name = name;
            IsNumeric = isNumeric;
        }

        // ===============================
        // KEY FLAG
        // ===============================
        private bool _isKey;
        public bool IsKey
        {
            get => _isKey;
            set
            {
                if (_isKey != value)
                {
                    _isKey = value;
                    OnPropertyChanged(nameof(IsKey));
                }
            }
        }

        // ===============================
        // DROPDOWN OPTIONS
        // ===============================
        private ObservableCollection<string> _strategyOptions
            = new ObservableCollection<string>();

        public ObservableCollection<string> StrategyOptions
        {
            get => _strategyOptions;
            set
            {
                _strategyOptions = value ?? new ObservableCollection<string>();
                OnPropertyChanged(nameof(StrategyOptions));
            }
        }

        // ⚠️ MUST MATCH XAML
        private string _selectedStrategy;
        public string SelectedStrategy
        {
            get => _selectedStrategy;
            set
            {
                if (_selectedStrategy != value)
                {
                    _selectedStrategy = value;
                    OnPropertyChanged(nameof(SelectedStrategy));
                }
            }
        }

        // ===============================
        // INotifyPropertyChanged
        // ===============================
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}