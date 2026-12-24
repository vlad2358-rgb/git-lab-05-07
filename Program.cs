using System;

class Program
{
    static void Main()
    {
        Console.Write("Purchase amount: ");
        decimal amount;
        if (!decimal.TryParse(Console.ReadLine(), out amount) || amount < 0)
        {
            Console.WriteLine("Invalid amount");
            return;
        }
        decimal rate = amount >= 5000m ? 0.15m : (amount >= 1000m ? 0.12m : 0m);
        Console.WriteLine("Total: {0:F2}", amount * (1 - rate));
    }
}
