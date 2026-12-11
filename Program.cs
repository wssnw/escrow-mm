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
            Console.WriteLine($"Gebühr ({GebuhrenSatz:P1}): CHF {gebuehr:F2}");
        }
    }
}
