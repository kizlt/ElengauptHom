using System.Globalization;

namespace ElengauptHom;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Главное меню ===");
            Console.WriteLine("1. Банковский счёт");
            Console.WriteLine("2. Электронный журнал");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");

            switch (Console.ReadLine())
            {
                case "1":
                    BankMenu();
                    break;
                case "2":
                    JournalMenu();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }

    static void BankMenu()
    {
        BankAccount account = new BankAccount();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- Банковский счёт ---");
            Console.WriteLine("1. Показать баланс");
            Console.WriteLine("2. Пополнить счёт");
            Console.WriteLine("3. Снять деньги");
            Console.WriteLine("4. Рассчитать проценты");
            Console.WriteLine("0. Назад");
            Console.Write("Выберите пункт: ");

            switch (Console.ReadLine())
            {
                case "1":
                    account.ShowBalance();
                    break;
                case "2":
                    Console.Write("Сумма пополнения: ");
                    if (TryReadDecimal(out decimal deposit))
                        account.Deposit(deposit);
                    else
                        Console.WriteLine("Некорректная сумма.");
                    break;
                case "3":
                    Console.Write("Сумма снятия: ");
                    if (TryReadDecimal(out decimal withdraw))
                        account.Withdraw(withdraw);
                    else
                        Console.WriteLine("Некорректная сумма.");
                    break;
                case "4":
                    Console.Write("Процентная ставка, %: ");
                    if (TryReadDouble(out double percent))
                        Console.WriteLine($"Начисленные проценты: {account.CalculateInterest(account.Balance, percent):F2}");
                    else
                        Console.WriteLine("Некорректная ставка.");
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }

    static void JournalMenu()
    {
        GradeJournal journal = new GradeJournal();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- Электронный журнал ---");
            Console.WriteLine("1. Добавить оценку");
            Console.WriteLine("2. Показать оценки");
            Console.WriteLine("3. Средний балл");
            Console.WriteLine("4. Максимальная оценка");
            Console.WriteLine("5. Отличник?");
            Console.WriteLine("0. Назад");
            Console.Write("Выберите пункт: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Оценка: ");
                    if (int.TryParse(Console.ReadLine(), out int grade))
                        journal.AddGrade(grade);
                    else
                        Console.WriteLine("Некорректная оценка.");
                    break;
                case "2":
                    journal.ShowGrades();
                    break;
                case "3":
                    if (journal.Count == 0)
                        Console.WriteLine("Оценок пока нет.");
                    else
                        Console.WriteLine($"Средний балл: {journal.CalculateAverage():F2}");
                    break;
                case "4":
                    if (journal.Count == 0)
                        Console.WriteLine("Оценок пока нет.");
                    else
                        Console.WriteLine($"Максимальная оценка: {journal.GetMaxGrade()}");
                    break;
                case "5":
                    if (journal.Count == 0)
                        Console.WriteLine("Оценок пока нет.");
                    else
                        Console.WriteLine(journal.IsExcellentStudent() ? "Студент — отличник." : "Студент не отличник.");
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }

    static bool TryReadDecimal(out decimal value)
    {
        string? input = Console.ReadLine();
        return decimal.TryParse(input?.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }

    static bool TryReadDouble(out double value)
    {
        string? input = Console.ReadLine();
        return double.TryParse(input?.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
}

class BankAccount
{
    public decimal Balance
    {
        get; 
        private set;
    }

    public void ShowBalance()
    {
        Console.WriteLine($"Текущий баланс: {Balance:F2}");
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть больше нуля.");
            return;
        }

        Balance += amount;
        Console.WriteLine($"Счёт пополнен на {amount:F2}. Баланс: {Balance:F2}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть больше нуля.");
            return;
        }

        if (CanWithdraw(amount))
        {
            Balance -= amount;
            Console.WriteLine($"Снято {amount:F2}. Баланс: {Balance:F2}");
        }
        else
        {
            Console.WriteLine("Недостаточно средств на счёте.");
        }
    }

    public decimal CalculateInterest(decimal balance, double percent)
    {
        return balance * (decimal)percent / 100m;
    }

    public bool CanWithdraw(decimal amount)
    {
        return amount <= Balance;
    }
}

class GradeJournal
{
    private readonly List<int> grades = new List<int>();

    public int Count => grades.Count;

    public void AddGrade(int grade)
    {
        grades.Add(grade);
        Console.WriteLine($"Оценка {grade} добавлена.");
    }

    public void ShowGrades()
    {
        if (grades.Count == 0)
        {
            Console.WriteLine("Оценок пока нет.");
            return;
        }

        Console.WriteLine("Оценки: " + string.Join(", ", grades));
    }

    public double CalculateAverage()
    {
        if (grades.Count == 0)
            return 0;

        int sum = 0;
        foreach (int grade in grades)
            sum += grade;

        return (double)sum / grades.Count;
    }

    public int GetMaxGrade()
    {
        if (grades.Count == 0)
            return 0;

        int max = grades[0];
        foreach (int grade in grades)
        {
            if (grade > max)
                max = grade;
        }

        return max;
    }

    public bool IsExcellentStudent()
    {
        return CalculateAverage() >= 4.5;
    }
}
