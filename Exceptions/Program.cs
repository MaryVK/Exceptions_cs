using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    class Program
    {
        static void Main(string[] args)
        {
            Money money1 = new Money(15, 75);
            Money money2 = new Money(64, 50);

            while(true)
            {
                Console.WriteLine($"Сумма 1: {money1.Hryvnas} грн {money1.Kopeykas} коп");
                Console.WriteLine($"Сумма 2: {money2.Hryvnas} грн {money2.Kopeykas} коп");

                Console.WriteLine("Выберите операцию: ");
                Console.WriteLine("1) Сумма 1 + сумма 2\n" +
                    "2) Сумма 1 - сумма 2\n" + 
                    "3) Сумма 1 * число\n" +
                    "4) Сумма 1 / число\n" +
                    "5) ++Сумма 1\n" +
                    "6) --Сумма 1\n" +
                    "7) Сумма 1 >  суммы 2 ?\n" +
                    "8) Сумма 1 <  суммы 2 ?\n" +
                    "9) Сумма 1 ==  сумме 2 ?\n" +
                    "10) Сумма 1 !=  сумме 2 ?\n" +
                    "0) Выход");

                Console.WriteLine("Ваш выбор: ");

                string choice = Console.ReadLine();

                try
                {
                    switch(choice)
                    {
                        case "1":
                            money1 = money1 + money2;
                            Console.WriteLine($"Результат: {money1.Hryvnas} грн {money1.Kopeykas} коп");
                            break;
                        case "2":
                            try
                            {
                                money1 = money1 - money2;
                                Console.WriteLine($"Результат: {money1.Hryvnas} грн {money1.Kopeykas} коп");
                            }
                            catch (BankruptException ex)
                            {
                                Console.WriteLine($"Ошибка: {ex.Message}");
                            }
                            break;
                        case "3":
                            Console.WriteLine("Введите число: ");
                            int num = int.Parse(Console.ReadLine());
                            money1 = money1 * num;
                            Console.WriteLine($"Результат: {money1.Hryvnas} грн {money1.Kopeykas} коп");
                            break;
                        case "4":
                            Console.WriteLine("Введите число: ");
                            num = int.Parse(Console.ReadLine());
                            money1 = money1 / num;
                            Console.WriteLine($"Результат: {money1.Hryvnas} грн {money1.Kopeykas} коп");
                            break;

                        case "5":
                            money1 = ++money1;
                            Console.WriteLine($"Результат: {money1.Hryvnas} грн {money1.Kopeykas} коп");
                            break;
                        case "6":
                            money1 = --money1;
                            Console.WriteLine($"Результат: {money1.Hryvnas} грн {money1.Kopeykas} коп");
                            break;
                        case "7":
                            Console.WriteLine(money1 > money2 ? "Сумма 1 > Суммы 2" : "Сумма 1 < Суммы 2");
                            break;
                        case "8":
                            Console.WriteLine(money1 < money2 ? "Сумма 1 < Суммы 2" : "Сумма 1 > Суммы 2");
                            break;
                        case "9":
                            Console.WriteLine(money1 == money2 ? "Сумма 1 == Сумме 2" : "Сумма 1 != Сумме 2");
                            break;
                        case "10":
                            Console.WriteLine(money1 != money2 ? "Сумма 1 != Сумме 2" : "Сумма 1 == Сумме 2");
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Неверный выбор !");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }
    }
}
