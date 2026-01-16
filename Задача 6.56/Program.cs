
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        string n = Console.ReadLine();

        int c2 = -1, c5 = -1;
        
        for (int i = 0; i < n.Length; i++)
        {
            if (n[i] == '2' && c2 == -1) c2 = i;
            if (n[i] == '5' && c5 == -1) c5 = i;
        }
        if (c2 < c5)
            Console.WriteLine($"2 levee");
        if (c2 > c5)
            Console.WriteLine($"5 levee");
    }
}