using Task2_OrderProcessingSystem;

namespace Task2_OrderProcessingSystem
{
    internal class Program
    {
        //Задание 2: Делегаты как параметры методов
        //Требования:
        //В каждой задаче организовать передачу делегата в качестве параметра метода.
        //Использовать два метода в качестве callback (методы обратного вызова).
        //Уровень сложности: 3.

        //11. Делегат для обработки заказов в магазине
        //Создайте делегат OrderHandler, который принимает сумму заказа.
        //Метод HandleOrder должен принимать сумму и делегат, который выполняет обработку.
        //Создайте методы ApplyDiscount и CalculateTax, передавайте их в HandleOrder.
        static void Main(string[] args)
        {
            OrderProcessor OrderProcessor1 = new OrderProcessor();
            OrderActions OrderActions1 = new OrderActions();

            // Передаём методы как делегаты
            OrderProcessor1.HandleOrder(1000, OrderActions1.ApplyDiscount);
            Console.WriteLine();

            OrderProcessor1.HandleOrder(1000, OrderActions1.CalculateTax);
       
        }
    }
}
