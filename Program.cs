using System;

namespace EscrowMM
{
    internal class Program
    {
        const decimal GebuhrenSatz = 0.015m;

        static void Main(string[] args)
        {
            Console.Write("Trade-Betrag in CHF: ");
            decimal betrag = decimal.Parse(Console.ReadLine()!);

            decimal gebuehr = betrag * GebuhrenSatz;
            decimal total = betrag - gebuehr;

            Console.WriteLine($"Gebühr: CHF {gebuehr:F2}");
            Console.WriteLine($"Auszahlung nach Gebühr: CHF {total:F2}");
        }
    }
}
