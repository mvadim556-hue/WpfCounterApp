using System.ComponentModel;
using System.Windows.Input;
using WpfApp1.Commands;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private int _counter;
        private readonly JsonFileService _fileService;

        public event PropertyChangedEventHandler? PropertyChanged;

        public int Counter
        {
            get => _counter;
            set
            {
                _counter = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Counter)));
            }
        }

        public ICommand IncrementCommand { get; }
        public ICommand DecrementCommand { get; }
        public ICommand Increment10Command { get; }
        public ICommand Decrement10Command { get; }
        public ICommand ResetCommand { get; }

        public MainViewModel()
        {
            _fileService = new JsonFileService();

            LoadCounter();

            IncrementCommand = new RelayCommand(Increment);
            DecrementCommand = new RelayCommand(Decrement);
            Increment10Command = new RelayCommand(Increment10);
            Decrement10Command = new RelayCommand(Decrement10);
            ResetCommand = new RelayCommand(Reset);
        }

        private void Increment()
        {
            Counter++;
        }

        private void Decrement()
        {
            Counter--;
        }

        private void Increment10()
        {
            Counter += 10;
        }

        private void Decrement10()
        {
            Counter -= 10;
        }

        private void Reset()
        {
            Counter = 0;
        }

        private void LoadCounter()
        {
            var data = _fileService.Load();
            Counter = data.CounterValue;
        }

        public void SaveCounter()
        {
            var data = new CounterData { CounterValue = Counter };
            _fileService.Save(data);
        }
    }
}