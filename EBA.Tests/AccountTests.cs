using System;
using EBA.Models;
using Xunit;

namespace EBA.Tests
{
    public class AccountTests
    {
        [Fact]
        public void StartsWithZeroBalance()
        {
            var account = new Account();
            Assert.Equal(0m, account.Balance);
        }

        [Fact]
        public void Deposit_Positive_IncreasesBalance()
        {
            var account = new Account();
            account.Deposit(1000m);
            Assert.Equal(1000m, account.Balance);
        }

        [Fact]
        public void Deposit_NonPositive_Throws()
        {
            var account = new Account();
            Assert.Throws<ArgumentException>(() => account.Deposit(0m));
            Assert.Throws<ArgumentException>(() => account.Deposit(-5m));
        }

        [Fact]
        public void Withdraw_Positive_DecreasesBalance()
        {
            var account = new Account();
            account.Deposit(1000m);
            account.Withdraw(400m);
            Assert.Equal(600m, account.Balance);
        }

        [Fact]
        public void Withdraw_InsufficientFunds_Throws()
        {
            var account = new Account();
            account.Deposit(200m);
            Assert.Throws<InvalidOperationException>(() => account.Withdraw(500m));
        }

        [Fact]
        public void Withdraw_NonPositive_Throws()
        {
            var account = new Account();
            Assert.Throws<ArgumentException>(() => account.Withdraw(0m));
            Assert.Throws<ArgumentException>(() => account.Withdraw(-1m));
        }
    }
}
