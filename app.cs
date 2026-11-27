using System; // version 1.0.0

class App
{
    static int Subtract(int a, int b)
    {
        return a - b;
    }

    static void Main()
    {
        Console.WriteLine("Калькулятор v2.0-FINAL");
        int result = Subtract(30, 12);
        Console.WriteLine($"Разность: {result}");

        Console.WriteLine("Введите первое число:");
        int number1;
        while (!int.TryParse(Console.ReadLine(), out number1))
        {
            Console.WriteLine("Некорректный ввод. Введите целое число:");
        }

        Console.WriteLine("Введите второе число:");
        int number2;
        while (!int.TryParse(Console.ReadLine(), out number2))
        {
            Console.WriteLine("Некорректный ввод. Введите целое число:");
        }

        Console.WriteLine("Выберите операцию (+, -, *):");
        string operation = Console.ReadLine();
        while (operation != "+" && operation != "-" && operation != "*")
        {
            Console.WriteLine("Неверный символ. Выберите операцию (+, -, *):");
            operation = Console.ReadLine();
        }

        switch (operation)
        {
            case "+":
                result = number1 + number2;
                break;
            case "-":
                result = number1 - number2;
                break;
            case "*":
                result = number1 * number2;
                break;
        }

        Console.WriteLine($"Результат: {result}");
    }
}
