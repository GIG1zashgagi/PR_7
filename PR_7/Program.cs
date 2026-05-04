using System;
using System.Collections.Generic;

namespace DebugPractice
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Практическая работа №7 - Отладка программы";
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("     ПРАКТИЧЕСКАЯ РАБОТА №7");
            Console.WriteLine("     ОТЛАДКА ПРОГРАММЫ РАЗЛИЧНЫМИ СПОСОБАМИ");
            Console.WriteLine(new string('=', 60));

            while (true)
            {
                ShowMenu();

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunFibonacciDemo();
                        break;
                    case "2":
                        RunGalaxiesDemo();
                        break;
                    case "3":
                        RunLettersDemo();
                        break;
                    case "4":
                        Console.Clear();
                        Console.WriteLine("\nСпасибо за использование программы! До свидания!\n");
                        return;
                    default:
                        Console.WriteLine("\nОшибка: неверный выбор. Пожалуйста, выберите 1, 2, 3 или 4.");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для возврата в главное меню...");
                Console.ReadKey();
                Console.Clear();
            }
        }

    }
}