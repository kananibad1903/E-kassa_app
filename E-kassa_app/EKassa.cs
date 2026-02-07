using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_kassa_app
{
    public class EKassa
    {
        public bool IsCreated { get; private set; } = false;
        public List<Account> Accounts { get; private set; } = new List<Account>();

        private Random random = new Random();

        public void Create()
        {
            IsCreated = true;
        }

        public bool AddAccount(string description, string currency, decimal initialAmount,
            out Account createdAccount, out string message)
        {
            createdAccount = null!;
            message = "";

            if (!IsCreated)
            {
                message = "Əvvəlcə E-Kassa yaradın (1-ci menyu).";
                return false;
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                message = "Açıqlama boş ola bilməz.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(currency))
            {
                message = "Pul vahidi boş ola bilməz.";
                return false;
            }

            if (initialAmount < 0)
            {
                message = "İlkin məbləğ mənfi ola bilməz.";
                return false;
            }

            string accNo = GenerateUniqueAccountNo();

            var account = new Account
            {
                AccountNo = accNo,
                Currency = currency.Trim().ToUpper(),
                Balance = initialAmount,
                Description = description.Trim(),
                Status = AccountStatus.Active
            };

            if (initialAmount > 0)
            {
                account.Transactions.Add(new Transaction
                {
                    Date = DateTime.Now,
                    Type = "Deposit",
                    Amount = initialAmount,
                    BalanceAfter = initialAmount,
                    Note = "İlkin balans"
                });
            }

            Accounts.Add(account);
            createdAccount = account;

            message = $"Hesab yaradıldı. Hesab nömrəsi: {accNo}";
            return true;
        }

        public Account GetAccountByNo(string accountNo)
        {
            return Accounts.FirstOrDefault(a => a.AccountNo == accountNo);
        }

        private string GenerateUniqueAccountNo()
        {
            while (true)
            {
                int num = random.Next(10000000, 100000000); 
                string accNo = num.ToString();

                if (!Accounts.Any(a => a.AccountNo == accNo))
                    return accNo;
            }
        }
    }
}
