using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//namespace З_0._8._09
//{
//    internal class Program
//    {
//        static void Main()
//        {
//            Console.Write(" Введите число:");
//            double number = Convert.ToDouble(Console.ReadLine());


//            if (number > 0)
//            {
//                Console.Write("Число положительное");
//            }
//            else if (number < 0)
//            {
//                Console.Write("Число отрицательное");
//            }
//            else
//            {
//                Console.Write("Число равно нулю");
//            }
//        }
//    }
//}


//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введите возраст: ");
//        string input = Console.ReadLine();

//        if (!int.TryParse(input, out int age))
//        {
//            Console.WriteLine("Ошибка: введите целое число.");
//            return;
//        }

//        Console.WriteLine(GetAgeCategory(age));
//    }

//    static string GetAgeCategory(int age)
//    {
//        if (age < 0)
//            return "Ошибка: возраст не может быть отрицательным.";
//        if (age < 12)         // 0..11
//            return "Ребёнок";
//        if (age <= 17)        // 12..17
//            return "Подросток";
//        // 18 и старше
//        return "Взрослый";
//    }
//}


//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введите число: ");
//        string input = Console.ReadLine();

//        if (!int.TryParse(input, out int number))
//        {
//            Console.WriteLine("Ошибка: введите целое число.");
//            return;
//        }

//        Console.WriteLine(IsEven(number) ? "Чётное" : "Нечётное");
//    }

//    static bool IsEven(int n)
//    {
//        return n % 2 == 0;
//    }
//}


//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введите оценку (0-100): ");
//        string input = Console.ReadLine();

//        if (!int.TryParse(input, out int score))
//        {
//            Console.WriteLine("Ошибка: введите целое число.");
//            return;
//        }

//        Console.WriteLine(GetGrade(score));
//    }

//    static string GetGrade(int score)
//    {
//        if (score < 0 || score > 100)
//            return "Ошибка: оценка должна быть от 0 до 100.";

//        if (score >= 90)
//            return "Отлично";
//        if (score >= 75)
//            return "Хорошо";
//        if (score >= 50)
//            return "Удовлетворительно";

//        return "Неудовлетворительно";
//    }
//}


//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введите первое число: ");
//        int a = int.Parse(Console.ReadLine());

//        Console.Write("Введите второе число: ");
//        int b = int.Parse(Console.ReadLine());

//        if (a > b)
//        {
//            Console.WriteLine($"Большее число: {a}");
//        }
//        else if (b > a)
//        {
//            Console.WriteLine($"Большее число: {b}");
//        }
//        else
//        {
//            Console.WriteLine("Числа равны.");
//        }
//    }
//}


//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введите первое число: ");
//        int a = int.Parse(Console.ReadLine());

//        Console.Write("Введите второе число: ");
//        int b = int.Parse(Console.ReadLine());

//        Console.Write("Введите третье число: ");
//        int c = int.Parse(Console.ReadLine());

//        int max = a; // предполагаем, что первое число — наибольшее

//        if (b > max)
//            max = b;

//        if (c > max)
//            max = c;

//        Console.WriteLine($"Наибольшее число: {max}");
//    }
//}



//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введите первое число: ");
//        double a = double.Parse(Console.ReadLine());

//        Console.Write("Введите второе число: ");
//        double b = double.Parse(Console.ReadLine());

//        Console.Write("Введите оператор (+, -, *, /): ");
//        char op = Console.ReadKey().KeyChar;
//        Console.WriteLine();

//        double result;

//        if (op == '+')
//        {
//            result = a + b;
//            Console.WriteLine($"Результат: {result}");
//        }
//        else if (op == '-')
//        {
//            result = a - b;
//            Console.WriteLine($"Результат: {result}");
//        }
//        else if (op == '*')
//        {
//            result = a * b;
//            Console.WriteLine($"Результат: {result}");
//        }
//        else if (op == '/')
//        {
//            if (b != 0)
//            {
//                result = a / b;
//                Console.WriteLine($"Результат: {result}");
//            }
//            else
//            {
//                Console.WriteLine("Ошибка: деление на ноль!");
//            }
//        }
//        else
//        {
//            Console.WriteLine("Ошибка: неизвестный оператор.");
//        }
//    }
//}


//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введите число: ");
//        int n = int.Parse(Console.ReadLine());

//        Console.WriteLine(" Отчёт о числе ");

//        // Проверка на натуральное
//        if (n > 0)
//            Console.WriteLine(" Число является натуральным.");
//        else
//            Console.WriteLine(" Число НЕ является натуральным (натуральные — только > 0).");

//        //  Чётность
//        if (n % 2 == 0)
//            Console.WriteLine(" Число чётное.");
//        else
//            Console.WriteLine(" Число нечётное.");

//        //  Проверка на простое или составное
//        if (n <= 1)
//        {
//            Console.WriteLine(" Число не является простым или составным.");
//        }
//        else
//        {
//            if (IsPrime(n))
//                Console.WriteLine(" Число простое.");
//            else
//                Console.WriteLine(" Число составное.");
//        }

    
//    }

    
//    static bool IsPrime(int number)
//    {
//        if (number < 2) return false;
//        for (int i = 2; i <= Math.Sqrt(number); i++)
//        {
//            if (number % i == 0)
//                return false;
//        }
//        return true;
//    }
//}
