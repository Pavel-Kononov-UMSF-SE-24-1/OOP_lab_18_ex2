using System;
using System.Collections.Generic;
using System.Linq;

class Task2
{
    static void Main()
    {
        Console.Write("Введіть натуральне число: ");
        string number = Console.ReadLine();

        if (string.IsNullOrEmpty(number) || !number.All(char.IsDigit))
        {
            Console.WriteLine("Помилка: введено не число.");
            return;
        } 

        List<char> result = new List<char>();
        int count = 0;

        for (int i = number.Length - 1; i >= 0; i--)
        {
            result.Add(number[i]);
            count++;
            if (count == 3 && i != 0)
            {
                result.Add(' ');
                count = 0;
            }
        }

        result.Reverse();
        Console.WriteLine("Форматоване число: " + new string(result.ToArray()));
    }
}
