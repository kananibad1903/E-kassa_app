using E_kassa_app;

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        

        EKassa ekassa = new EKassa();

        while (true)
        {
            
            Console.WriteLine("===== E-KASSA SİSTEMİ =====");
            Console.WriteLine("1. E-Kassa yarat");
            Console.WriteLine("2. E-Kassaya bağlı hesab yarat");
            Console.WriteLine("3. E-kassaya bağlı bütün hesabları göstər");
            Console.WriteLine("4. Hesab nömrəsinə görə hesabı görüntüləmək");
            Console.WriteLine("5. Çıxış");
            Console.Write("Seçiminiz: ");

            string choice = Console.ReadLine();

            if (choice == "5")
                break;

            switch (choice)
            {
                case "1":
                    CreateEKassa(ekassa);
                    break;
                case "2":
                    CreateAccountsFlow(ekassa);
                    break;
                case "3":
                    ShowAllAccounts(ekassa);
                    break;
                case "4":
                    ViewAccountByNo(ekassa);
                    break;
                default:
                    Pause("Yanlış seçim! Enter...");
                    break;
            }
        }

        Console.WriteLine("Çıxış edildi.");
    }

    static void CreateEKassa(EKassa ekassa)
    {
        Console.Clear();

        if (ekassa.IsCreated)
        {
            Pause("E-Kassa artıq yaradılıb. Enter...");
            return;
        }

        ekassa.Create();
        Pause("E-Kassa uğurla yaradıldı. Enter...");
    }

    static void CreateAccountsFlow(EKassa ekassa)
    {
        Console.Clear();

        if (!ekassa.IsCreated)
        {
            Pause("Əvvəlcə E-Kassa yaradın. Enter...");
            return;
        }

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Hesab yarat ===");

            Console.Write("Açıqlama (məs: Maaş hesabı): ");
            string desc = Console.ReadLine() ;

            Console.Write("Pul vahidi (AZN/USD/EUR...): ");
            string currency = Console.ReadLine() ?? "";

            decimal initial = ReadDecimal("İlkin məbləğ: ", allowZero: true);

            bool ok = ekassa.AddAccount(desc, currency, initial, out Account created, out string msg);
            Console.WriteLine(msg);

            if (ok)
            {
                Console.WriteLine("Yaradılan hesab:");
                PrintAccountsTable(new List<Account> { created });
            }

            Console.Write("\nBaşqa hesabınız var? (B - bəli / başqa - xeyr): ");
            string again = (Console.ReadLine() ?? "").Trim();
            if (!again.Equals("B", StringComparison.OrdinalIgnoreCase))
                break;
        }

        Pause("Əsas menyu üçün Enter...");
    }

    static void ShowAllAccounts(EKassa ekassa)
    {
        Console.Clear();

        if (!ekassa.IsCreated)
        {
            Pause("Əvvəlcə E-Kassa yaradın. Enter...");
            return;
        }

        if (ekassa.Accounts.Count == 0)
        {
            Pause("Heç bir hesab yoxdur. Enter...");
            return;
        }

        Console.WriteLine("=== Bütün hesablar ===");
        PrintAccountsTable(ekassa.Accounts);
        Pause("Enter...");
    }

    static void ViewAccountByNo(EKassa ekassa)
    {
        Console.Clear();

        if (!ekassa.IsCreated || ekassa.Accounts.Count == 0)
        {
            Pause("E-Kassa və hesablar olmalıdır. Enter...");
            return;
        }

        Console.Write("Hesab nömrəsi (8 rəqəm): ");
        string accNo = (Console.ReadLine() ?? "").Trim();

        Account? account = ekassa.GetAccountByNo(accNo);
        if (account == null)
        {
            Pause("Hesab tapılmadı. Enter...");
            return;
        }

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Hesab məlumatı ===");
            PrintAccountsTable(new List<Account> { account });

            Console.WriteLine("a) Hesaba pul yatır");
            Console.WriteLine("b) Hesabdan pul çəkmək");
            Console.WriteLine("c) Hesab hərəkətlərini göstər");
            Console.WriteLine("d) Hesabı Active / Deactive et");
            Console.WriteLine("e) Əsas menyuya geri dön");
            Console.Write("Seçiminiz: ");

            string ch = (Console.ReadLine() ?? "").Trim().ToLower();
            if (ch == "e") break;

            switch (ch)
            {
                case "a":
                    decimal dep = ReadDecimal("Yatırılacaq məbləğ: ", allowZero: false);
                    account.Deposit(dep, out string depMsg);
                    Pause(depMsg + " Enter...");
                    break;

                case "b":
                    decimal wd = ReadDecimal("Çəkiləcək məbləğ: ", allowZero: false);
                    account.Withdraw(wd, out string wdMsg);
                    Pause(wdMsg + " Enter...");
                    break;

                case "c":
                    ShowTransactions(account);
                    break;

                case "d":
                    account.ToggleStatus();
                    Pause($"Yeni status: {account.Status}. Enter...");
                    break;

                default:
                    Pause("Yanlış seçim. Enter...");
                    break;
            }
        }
    }

    static void ShowTransactions(Account account)
    {
        Console.Clear();
        Console.WriteLine("=== Hesab hərəkətləri ===");
        Console.WriteLine($"Hesab: {account.AccountNo} | Valyuta: {account.Currency} | Status: {account.Status}");
        Console.WriteLine(new string('-', 80));

        if (account.Transactions.Count == 0)
        {
            Pause("Hərəkət yoxdur. Enter...");
            return;
        }

        Console.WriteLine($"{"Tarix",-20} | {"Tip",-8} | {"Məbləğ",10} | {"Balans",10} | Qeyd");
        Console.WriteLine(new string('-', 80));

        foreach (var t in account.Transactions)
        {
            Console.WriteLine($"{t.Date:yyyy-MM-dd HH:mm:ss} | {t.Type,-8} | {t.Amount,10} | {t.BalanceAfter,10} | {t.Note}");
        }

        Pause("\nEnter...");
    }

    static void PrintAccountsTable(List<Account> accounts)
    {
        Console.WriteLine($"{"Hesab NO",-12} {"Balans",10} {"Pul vahidi",-10} {"Açıqlama",-20} {"Vəziyyət",-10}");
        Console.WriteLine(new string('-', 70));

        foreach (var a in accounts)
        {
            Console.WriteLine($"{a.AccountNo,-12} {a.Balance,10} {a.Currency,-10} {TrimTo(a.Description, 20),-20} {a.Status,-10}");
        }
    }

    static string TrimTo(string text, int maxLen)
    {
        text = (text ?? "").Trim();
        if (text.Length <= maxLen) return text;
        return text.Substring(0, maxLen - 3) + "...";
    }

    static decimal ReadDecimal(string label, bool allowZero)
    {
        while (true)
        {
            Console.Write(label);
            string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

            if (decimal.TryParse(input, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out decimal value))
            {
                if (!allowZero && value <= 0)
                {
                    Console.WriteLine("Məbləğ 0-dan böyük olmalıdır.");
                    continue;
                }

                if (allowZero && value < 0)
                {
                    Console.WriteLine("Məbləğ mənfi ola bilməz.");
                    continue;
                }

                return value;
            }

            Console.WriteLine("Düzgün rəqəm daxil edin.");
        }
    }

    static void Pause(string message)
    {
        Console.WriteLine(message);
        Console.ReadLine();
    }
}
