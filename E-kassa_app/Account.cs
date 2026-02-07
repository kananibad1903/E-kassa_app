using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_kassa_app
{
    public enum AccountStatus
    {
        Active,
        Deactive
    }

    public class Account
    {
        public string AccountNo { get; set; } 
        public string Currency { get; set; }
        public decimal Balance { get; set; }
        public string Description { get; set; }
        public AccountStatus Status { get; set; } = AccountStatus.Active;

        public List<Transaction> Transactions { get; set; } = new List<Transaction>();

        public bool Deposit(decimal amount, out string message)
        {
            message = "";

            if (Status == AccountStatus.Deactive)
            {
                message = "Hesab Deactive-dır. Əməliyyat icra olunmadı.";
                return false;
            }

            if (amount <= 0)
            {
                message = "Məbləğ 0-dan böyük olmalıdır.";
                return false;
            }

            Balance += amount;

            Transactions.Add(new Transaction
            {
                Date = DateTime.Now,
                Type = "Deposit",
                Amount = amount,
                BalanceAfter = Balance,
                Note = "Pul yatırıldı"
            });

            message = "Pul uğurla yatırıldı.";
            return true;
        }

        public bool Withdraw(decimal amount, out string message)
        {
            message = "";

            if (Status == AccountStatus.Deactive)
            {
                message = "Hesab Deactive-dır. Əməliyyat icra olunmadı.";
                return false;
            }

            if (amount <= 0)
            {
                message = "Məbləğ 0-dan böyük olmalıdır.";
                return false;
            }

            if (amount > Balance)
            {
                message = "Xəta: Məbləğ balansdan çoxdur. Əməliyyat icra olunmadı.";
                return false;
            }

            Balance -= amount;

            Transactions.Add(new Transaction
            {
                Date = DateTime.Now,
                Type = "Withdraw",
                Amount = amount,
                BalanceAfter = Balance,
                Note = "Pul çəkildi"
            });

            message = "Pul uğurla çəkildi.";
            return true;
        }

        public void ToggleStatus()
        {
            Status = (Status == AccountStatus.Active) ? AccountStatus.Deactive : AccountStatus.Active;
        }
    }
}
