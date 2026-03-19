using System;
using System.Threading;
using System.Threading.Tasks;

class BankAccount
{
    private readonly object locker = new();
    public int Balance { get; private set; }

    public BankAccount(int initialbalance)
    {
        Balance = initialbalance;
    }

    public void WithdrawWithoutLock(int amount)
    {
        if (Balance >= amount)
        {
            Thread.Sleep(10);
            Balance -= amount;
            Console.WriteLine($"Снято {amount}, баланс: {Balance}");
        }
        else
        {
            Console.WriteLine($"Недостаточно средств, баланс: {Balance}");
        }
    }

    public void WithdrawWithLock(int amount)
    {
        lock (locker)
        {
            if (Balance >= amount)
            {
                Thread.Sleep(10);
                Balance -= amount;
                Console.WriteLine($"Снято {amount}, баланс: {Balance}");
            }
            else
            {
                Console.WriteLine($"Недостаточно средств, баланс: {Balance}");
            }
        }
    }
}

class Program
{
    static async Task Main()
    {
        Console.WriteLine("1.Без синхронизации");
        var account1 = new BankAccount(1000);

        var taskgroup1 = new Task[10];
        for (int i = 0; i < 10; i++)
        {
            taskgroup1[i] = Task.Run(() => account1.WithdrawWithoutLock(150));
        }

        await Task.WhenAll(taskgroup1);
        Console.WriteLine($"Итоговый баланс: {account1.Balance}\n");

        Console.WriteLine("2.С блокировкой");
        var account2 = new BankAccount(1000);

        var taskgroup2 = new Task[10];
        for (int i = 0; i < 10; i++)
        {
            taskgroup2[i] = Task.Run(() => account2.WithdrawWithLock(150));
        }

        await Task.WhenAll(taskgroup2);
        Console.WriteLine($"Итоговый баланс: {account2.Balance}");
    }
}