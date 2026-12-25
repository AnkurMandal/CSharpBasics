using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    public class BankAccount
    {
        private decimal _balance; //hidden data

        public decimal Balance => _balance; //read-only from outside

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be positive");
            }
            _balance += amount;
        }

        public void Withdraw(decimal amount) { 
            if(amount > _balance)
            {
                throw new InvalidOperationException("Insufficient balance");
            }
            _balance -=amount;
        }
    }
}
