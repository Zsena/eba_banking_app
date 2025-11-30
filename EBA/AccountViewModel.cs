using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;
using EBA.Models;
using EBA.Validation;

namespace EBA.ViewModels
{
    public class AccountViewModel : INotifyPropertyChanged
    {
        private readonly Account _account;
        private string _amountText = string.Empty;
        private string _message = string.Empty;
        private Brush _messageBrush = DefaultBrush;

        private static readonly Brush DefaultBrush = new SolidColorBrush(Color.FromRgb(220, 227, 240));

        public event PropertyChangedEventHandler? PropertyChanged;

        public AccountViewModel()
        {
            _account = new Account();
            History = new ObservableCollection<TransactionEntry>();
            DepositCommand = new RelayCommand(Deposit);
            WithdrawCommand = new RelayCommand(Withdraw);

            OnPropertyChanged(nameof(Balance));
            AddHistory("Kezdo", 0, _account.Balance, DefaultBrush);
        }

        public decimal Balance => _account.Balance;

        public string AmountText
        {
            get => _amountText;
            set { _amountText = value; OnPropertyChanged(); }
        }

        public string Message
        {
            get => _message;
            set { _message = value; OnPropertyChanged(); }
        }

        public Brush MessageBrush
        {
            get => _messageBrush;
            set { _messageBrush = value; OnPropertyChanged(); }
        }

        public ICommand DepositCommand { get; }
        public ICommand WithdrawCommand { get; }
        public ObservableCollection<TransactionEntry> History { get; }

        private void Deposit()
        {
            try
            {
                if (!TryParsePositiveAmount(out var amount)) return;
                _account.Deposit(amount);
                OnPropertyChanged(nameof(Balance));
                SetMessage($"Sikeres betet: +{amount} HUF", Brushes.ForestGreen);
                AddHistory("Betet", amount, _account.Balance, Brushes.ForestGreen);
            }
            catch (Exception ex)
            {
                SetMessage(ex.Message, Brushes.Red);
            }
        }

        private void Withdraw()
        {
            try
            {
                if (!TryParsePositiveAmount(out var amount)) return;
                _account.Withdraw(amount);
                OnPropertyChanged(nameof(Balance));
                SetMessage($"Sikeres kivet: -{amount} HUF", Brushes.DarkOrange);
                AddHistory("Kivet", -amount, _account.Balance, Brushes.DarkOrange);
            }
            catch (Exception ex)
            {
                SetMessage(ex.Message, Brushes.Red);
            }
        }

        private bool TryParsePositiveAmount(out decimal amount)
        {
            Message = string.Empty;
            MessageBrush = DefaultBrush;
            if (!DecimalPositiveValidationRule.TryValidate(AmountText, CultureInfo.CurrentCulture, out amount, out var error))
            {
                SetMessage(error, Brushes.Red);
                return false;
            }

            return true;
        }

        private void SetMessage(string text, Brush brush)
        {
            MessageBrush = brush;
            Message = text;
        }

        private void AddHistory(string type, decimal amount, decimal balanceAfter, Brush color)
        {
            History.Insert(0, new TransactionEntry(DateTime.Now, type, amount, balanceAfter, color));
        }

        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name ?? string.Empty));
    }

    public class TransactionEntry
    {
        public TransactionEntry(DateTime timestamp, string type, decimal amount, decimal balanceAfter, Brush color)
        {
            Timestamp = timestamp;
            Type = type;
            Amount = amount;
            BalanceAfter = balanceAfter;
            Color = color;
        }

        public DateTime Timestamp { get; }
        public string Type { get; }
        public decimal Amount { get; }
        public decimal BalanceAfter { get; }
        public Brush Color { get; }
        public string AmountDisplay => $"{(Amount >= 0 ? "+" : string.Empty)}{Amount} HUF";
    }
}
