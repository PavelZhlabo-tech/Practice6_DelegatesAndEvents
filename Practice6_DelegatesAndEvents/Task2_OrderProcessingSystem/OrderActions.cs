using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2_OrderProcessingSystem
{
    class OrderActions
    {
        // Метод 1: считаем сумму товара со скидкой
        public void ApplyDiscount(double amount)
        {
            double discounted = amount * 0.9;
            Console.WriteLine($"Сумма со скидкой 10%: {discounted} руб.");
        }

        // Метод 2: Считаем сумму товара с налогом
        public void CalculateTax(double amount)
        {
            double taxed = amount * 1.2;
            Console.WriteLine($"Сумма с налогом 20%: {taxed} руб.");
        }
    }
}
