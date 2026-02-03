using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class Program
    {
        public static void Main(string[] args)
        {
           

            Console.WriteLine("Эта программа представляет собой простейщий калькулятор.\n" +
                    "Введите первое число: ");
            double number1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Введите второе число: ");

            double number2  = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Выберите (введите символ) операцию: * (умножение), / (деление), + (сложение), - (вычитание): ");

            char operation = Convert.ToChar(Console.ReadLine());

            if (operation == '*')
            {
                Console.WriteLine($"Ваш результат: {number1 * number2}");
            }

            else if (operation == '+')
            {
                Console.WriteLine($"Ваш результат: {number1 + number2}");
            }

            else if (operation == '-')
            {
                Console.WriteLine($"Ваш результат: {number2 - number1}");
            }

            else if (operation == '/')
            {
                Console.WriteLine($"Ваш результат: {number2 / number1}");
            }

            else
            {
                Console.WriteLine("Вы ввели не знак");
            }
        }
    }
}
