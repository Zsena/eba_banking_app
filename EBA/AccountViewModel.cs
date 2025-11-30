using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using EBA.Models;
using EBA.Validation;

namespace EBA.ViewModels
{
    public class AccountViewModel : INotifyPropertyChanged
    {
        private readonly Account _account;
        private string _amountText = string.Empty;
        private string _message = string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;

        public AccountViewModel()
        {
            _account = new Account();
            DepositCommand = new RelayCommand(Deposit);
            WithdrawCommand = new RelayCommand(Withdraw);

            OnPropertyChanged(nameof(Balance));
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

        public ICommand DepositCommand { get; }
        public ICommand WithdrawCommand { get; }

        private void Deposit()
        {
            try
            {
                if (!TryParsePositiveAmount(out var amount)) return;
                _account.Deposit(amount);
                OnPropertyChanged(nameof(Balance));
                Message = $"Sikeres betét: +{amount} HUF";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }

        private void Withdraw()
        {
            try
            {
                if (!TryParsePositiveAmount(out var amount)) return;
                _account.Withdraw(amount);
                OnPropertyChanged(nameof(Balance));
                Message = $"Sikeres kivét: -{amount} HUF";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }

        private bool TryParsePositiveAmount(out decimal amount)
        {
            Message = string.Empty;
            if (!DecimalPositiveValidationRule.TryValidate(AmountText, CultureInfo.CurrentCulture, out amount, out var error))
            {
                Message = error;
                return false;
            }

            return true;
        }

        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
