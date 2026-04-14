using System;

namespace Menu1
{
    class Program
    {
        static void Main()
        {
            byte orderByte = 0;

            Console.WriteLine("Выберите блюда: ");
            Console.WriteLine("1 — Пицца");
            Console.WriteLine("2 — Бургер 2");
            Console.WriteLine("3 — Оливье 3");
            Console.WriteLine("4 — Цезарь 4");
            Console.WriteLine("5 — Борщ 5");
            Console.WriteLine("6 — Шаурма 6");
            Console.WriteLine("7 — Картошка 7");
            Console.WriteLine("8 — Сосиськи 8");
            Console.WriteLine("Введите номер блюда для добавления, или 0 для завершения.");

            while (true)
            {
                int choice = int.Parse(Console.ReadLine());
                if (choice == 0) break;

                if (choice >= 1 && choice <= 8)
                {
                    orderByte |= (byte)(1 << (choice - 1));
                }
                else
                {
                    Console.WriteLine("Неверный номер блюда, попробуйте снова.");
                }
            }

            Console.WriteLine($"Зак заказанные блюда: 0x{orderByte:X2}");

            for (int i = 1; i <= 8; i++)
            {
                if ((orderByte & (1 << (i - 1))) != 0)
                {
                    Console.WriteLine($"Блюдо {i} выбрано");
                }
            }
        }
    }
}