using System;
using System.Collections.Generic;
using System.Text;

namespace Day_5.bankSystem
{
    public class SavingsAccount : BankAccount
    {
        public SavingsAccount(string owner, decimal amount, decimal interestRate) : base(owner, amount)
        {
            InterestRate = interestRate;
        }

        public decimal InterestRate { get; private set; } = 5m;


        public void AddInterest() 
        {
            decimal interestAmount = balance * (InterestRate / 100m);
            Deposit(interestAmount);
        }
    }
}
