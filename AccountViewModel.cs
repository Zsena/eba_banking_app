using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using EBA.Models;

namespace EBA.ViewModels
{
    public class AccountViewModel : INotifyPropertyChanged
    {
        private readonly Account _account;
        private decimal _amount;
        private string _message;

        public event PropertyChangedEventHandler PropertyChanged;

        public AccountViewModel()
        {
            _account = new Account();
            DepositCommand = new RelayCommand(Deposit);
            WithdrawCommand = new RelayCommand(Withdraw);

            OnPropertyChanged(nameof(Balance));
        }

        public decimal Balance => _account.Balance;

        public decimal Amount
        {
            get => _amount;
            set { _amount = value; OnPropertyChanged(); }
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
                _account.Deposit(Amount);
                OnPropertyChanged(nameof(Balance));
                Message = $"Sikeres betét: +{Amount} HUF";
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
                _account.Withdraw(Amount);
                OnPropertyChanged(nameof(Balance));
                Message = $"Sikeres kivét: -{Amount} HUF";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }

        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}