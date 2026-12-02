using System;

internal class Validator
{
    public decimal ReadDecimal(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        decimal result = 0m;

        while (!decimal.TryParse(input, out result) ||
            result < 0)
        {
            Console.WriteLine("Число >= 0");
            Console.WriteLine();
            Console.Write(prompt);
            input = Console.ReadLine();
        }
        return result;
    }

    public int ReadInt(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        int result = 0;

        while (!int.TryParse(input, out result))
        {
            Console.WriteLine("Только цифры");
            Console.WriteLine();
            Console.Write(prompt);
            input = Console.ReadLine();
        }
        return result;
    }

    public int ReadPositiveInt(string prompt)
    {
        int result;
        do
        {
            result = ReadInt(prompt);
            if (result <= 0)
            {
                Console.WriteLine("Число > 0");
            }
        } while (result <= 0);
        return result;
    }

    public int ReadRangeInt(
        string prompt, int min, int max)
    {
        int result;
        do
        {
            result = ReadInt(prompt);
            if (result < min || result > max)
            {
                Console.WriteLine(
                    $"Ошибка: от {min} до {max}");
            }
        } while (result < min || result > max);
        return result;
    }

    public string ReadNonEmptyString(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine(
                "Строка не может быть пустой");
            Console.Write(prompt);
            input = Console.ReadLine();
        }
        return input!;
    }
}