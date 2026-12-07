using System;
using System.Collections.Generic;
using System.Text;

namespace Day_5.bankSystem
{
    public class BankAccount
    {
        public string Owner { get; private set; }
        public decimal balance { get; private set; }

        public BankAccount(string owner, decimal initialBalance)
        {
            Owner = owner;
            balance = initialBalance;
        }
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("angarishze arasakmarisi tanxaa");
            }
            balance += amount;
        }
        public void Withdraw(decimal amount) 
        {
            if(amount <= 0) 
            {
                throw new ArgumentException("angarishze arasakmarisi tanxaa");
            }
            else 
            {
                if(amount  > balance)
                {
                    throw new ArgumentException("mititebuli tanxa tqvens balansze metia");
                }
                else 
                {
                    balance = balance - amount;
                }
            }
        }
    }
}
