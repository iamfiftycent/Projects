using System;

namespace Project1
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Для доступа к ресурсу подтвердите свой возраст: Вам есть 18?");

            string otvet = Console.ReadLine();

            if (otvet == "Да" || otvet == "да" || otvet == "есть" || otvet == "Есть")
            {
                Console.WriteLine("Доступ к ресурсу разрешен!");
            }

            else
            {
                Console.WriteLine("А разрешение от родителей есть?))");
                otvet = Console.ReadLine();
                
                if (otvet == "Да" || otvet == "да" || otvet == "есть" || otvet == "Есть")
                {
                    Console.WriteLine("Доступ к ресурсу разрешен!");
                }

                else
                {
                    Console.WriteLine("Доступ к ресурсу запрещен!");
                }
            }

        }


    }
}