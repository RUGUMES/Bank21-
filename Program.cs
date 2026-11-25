using System;

namespace bank1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Объявление
            double summa = 0;
            int srok = 0;
            string temp;
            bool isNotError;

            //Ввод данных
            do
            {
                Console.WriteLine("Введите ваш баланс:");
                temp = Console.ReadLine();

                try
                {
                    summa = Convert.ToDouble(temp);
                    isNotError = summa > 0;

                    if (isNotError)
                    {
                        Console.WriteLine("Молодец!");
                    }
                    else
                    {
                        Console.WriteLine("Сумма должна быть больше 0");
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Вы ввели некорректную сумму, введите корректные данные");
                    isNotError = false;
                }
            }
            while (isNotError == false);

            //Ввод срока вклада
            do
            {
                Console.WriteLine("Введите срок вклада в годах:");
                temp = Console.ReadLine();

                try
                {
                    srok = Convert.ToInt32(temp);

                    if (srok > 0)
                    {
                        isNotError = true;
                        Console.WriteLine("Молодец!");
                    }
                    else
                    {
                        Console.WriteLine("Срок должен быть больше 0");
                        isNotError = false;
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Вы ввели некорректный срок, введите целое число");
                    isNotError = false;
                }
            }
            while (isNotError == false);

            //Получение банковского процента через датчик случайных чисел
            Random rnd = new Random();
            int procent = rnd.Next(1, 21);

            //Банковские расчёты
            double nadbavka;
            double itog;

            nadbavka = summa * procent * srok / 100;
            itog = summa + nadbavka;

            //Вывод результатов
            Console.WriteLine("Ваш баланс: " + summa);
            Console.WriteLine("Срок вклада: " + srok);
            Console.WriteLine("Банковский процент: " + procent + "%");
            Console.WriteLine("Банковская надбавка: " + nadbavka);
            Console.WriteLine("Сумма вклада в конце срока: " + itog);

            Console.ReadKey();
        }
    }
}