using System;

namespace BoardGame_Store
{
    // Класс для расчета скидок
    public static class DiscountHelper
    {
        // Считаем процент скидки в зависимости от суммы и даты
        public static decimal GetDiscount(decimal sum, DateTime date)
        {
            decimal discount = 0;

            // Скидки от суммы
            if (sum >= 10000)
            {
                discount = 15;
            }
            else if (sum >= 5000)
            {
                discount = 10;
            }
            else if (sum >= 2000)
            {
                discount = 5;
            }

            // Проверяем праздничные дни (если скидка меньше 15%, ставим 15%)
            if (date.Month == 12 && date.Day >= 20)
            {
                if (discount < 15)
                {
                    discount = 15;
                }
            }
            if (date.Month == 2 && date.Day == 23)
            {
                if (discount < 15)
                {
                    discount = 15;
                }
            }
            if (date.Month == 3 && date.Day == 8)
            {
                if (discount < 15)
                {
                    discount = 15;
                }
            }

            return discount;
        }

        // Переводим процент в рубли
        public static decimal GetDiscountAmount(decimal sum, decimal percent)
        {
            return Math.Round(sum * percent / 100, 2);
        }

        // Считаем итоговую сумму к оплате
        public static decimal GetTotal(decimal sum, decimal discountAmount)
        {
            return sum - discountAmount;
        }
    }
}