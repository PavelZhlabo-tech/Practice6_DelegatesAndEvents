using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2_OrderProcessingSystem
{
    class OrderProcessor
    {
        // Метод, принимающий сумму и делегат-обработчик
        public void HandleOrder(double amount, HandleOrder handler)
        {
            Console.WriteLine($"Обработка заказа на сумму: {amount} руб.");
            handler(amount); // вызов callback
        }
    }
}
