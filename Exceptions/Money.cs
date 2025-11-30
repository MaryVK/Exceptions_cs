using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
   public class Money
    {
        public int Hryvnas { get; private set; }
        public int Kopeykas { get; private set; }

        public Money(int hryvnas, int kopeykas)
        {
            int total_sum = hryvnas * 100 + kopeykas; // перевожу всё в копейки

            if (total_sum < 0)
            {
                throw new BankruptException("Банкрот: сумма не может быть отрицательной!");
            }
            else
            {
                Hryvnas = total_sum / 100;
                Kopeykas = total_sum % 100;
            }

                
        }

        private int TotalKopeykas()
        {
            return Hryvnas * 100 + Kopeykas;
        }

        private static Money TotalSum(int total)   // приним. сумму в коп., переводит в грн, возвращ. экземпляр Money
        {
            if (total < 0)
            {
                throw new BankruptException("Банкрот: получено отрицательную сумму!");
            }

            else
            {
                return new Money(total / 100, total % 100);
            }
        }

        public static Money operator+(Money sum1, Money sum2)
        {
            return TotalSum(sum1.TotalKopeykas() + sum2.TotalKopeykas());
        }

        public static Money operator-(Money sum1, Money sum2)
        {
            int result =  sum1.TotalKopeykas() - sum2.TotalKopeykas();
            if (result < 0)
            {
                throw new BankruptException("Отрицательный результат !");
            }
            else
            {
                return TotalSum(result);
            } 
        }

        public static Money operator*(Money sum1, int num)
        {
            return TotalSum(sum1.TotalKopeykas() * num);
        }

        public static Money operator/(Money sum1, int num)
        {
            if(num == 0)
            {
                throw new DivideByZeroException("Деление на ноль невозможно !");
            }
            return TotalSum(sum1.TotalKopeykas() / num);
        }

        public static Money operator++(Money sum1)
        {
            return TotalSum(sum1.TotalKopeykas() + 1);
        }

        public static Money operator--(Money sum1)
        {
            return TotalSum(sum1.TotalKopeykas() - 1);
        } 

        public static bool operator > (Money sum1, Money sum2)
        {
            return sum1.TotalKopeykas() > sum2.TotalKopeykas();
        }

        public static bool operator < (Money sum1, Money sum2)
        {
            return sum1.TotalKopeykas() < sum2.TotalKopeykas();
        }

        public static bool operator == (Money sum1, Money sum2)
        {
            return sum1.TotalKopeykas() == sum2.TotalKopeykas();
        }

        public static bool operator != (Money sum1, Money sum2)
        {
            return sum1.TotalKopeykas() != sum2.TotalKopeykas();
        }
    }
}
