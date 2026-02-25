using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParallelogramCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Калькулятор площади и периметра параллелограмма ===\n");

            // Точка останова №1 - начало ввода данных
            Console.WriteLine("Введите длину основания параллелограмма (в см):");
            double baseLength = GetPositiveDoubleFromUser();

            Console.WriteLine("Введите длину боковой стороны параллелограмма (в см):");
            double sideLength = GetPositiveDoubleFromUser();

            Console.WriteLine("Введите высоту параллелограмма (в см):");
            double height = GetPositiveDoubleFromUser();

            // Точка останова №2 - после ввода всех данных, перед вычислениями
            Console.WriteLine("\n--- Введенные данные ---");
            Console.WriteLine($"Основание: {baseLength} см");
            Console.WriteLine($"Боковая сторона: {sideLength} см");
            Console.WriteLine($"Высота: {height} см");

            // Вычисление периметра и площади
            double perimeter = CalculatePerimeter(baseLength, sideLength);
            double area = CalculateArea(baseLength, height);

            // Точка останова №3 - после вычислений, перед выводом результатов
            Console.WriteLine("\n--- Результаты вычислений ---");
            Console.WriteLine($"Периметр параллелограмма: {perimeter:F2} см");
            Console.WriteLine($"Площадь параллелограмма: {area:F2} кв. см");

            // Дополнительная информация
            Console.WriteLine("\n--- Проверка корректности данных ---");
            if (height > sideLength)
            {
                Console.WriteLine("Примечание: Высота больше боковой стороны - возможна некорректная форма параллелограмма");
            }
            else if (height == sideLength)
            {
                Console.WriteLine("Это прямоугольник (высота равна боковой стороне)");
            }
            else
            {
                Console.WriteLine("Данные корректны для параллелограмма");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        /// Получение положительного числа от пользователя
        static double GetPositiveDoubleFromUser()
        {
            double value;
            while (true)
            {
                string input = Console.ReadLine();
                if (double.TryParse(input, out value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Ошибка! Введите положительное число:");
            }
        }

        /// Вычисление периметра параллелограмма
        /// P = 2 * (a + b), где a - основание, b - боковая сторона
        static double CalculatePerimeter(double baseLength, double sideLength)
        {
            return 2 * (baseLength + sideLength);
        }

        /// Вычисление площади параллелограмма
        /// S = a * h, где a - основание, h - высота
        static double CalculateArea(double baseLength, double height)
        {
            return baseLength * height;
        }
    }
}