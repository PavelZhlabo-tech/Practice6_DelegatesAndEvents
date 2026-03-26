namespace Task4_WaterLevelMonitoringSystem
{
    internal class Program
    {
        //Задание 4: Реализация паттерна "Издатель-Подписчик" (EventHandler)
        //Требования:
        // В каждой задаче должен быть класс-издатель с событиями, основанными на
        //EventHandler.
        // Должен быть промежуточный класс, который подписывает подписчиков на
        //события издателя.

        // Два подписчика, которые обрабатывают событие.
        // Уровень сложности: 4.

        //Два подписчика, которые обрабатывают событие.
        //Уровень сложности: 4.

        //11. Контроль уровня воды в резервуаре
        //Создайте класс WaterTankSensor с событием WaterLevelChanged.
        //Промежуточный класс WaterMonitor подписывает PumpController(включает насос) и
        //WarningSystem(предупреждает о переполнении).
        static void Main(string[] args)
        {

            WaterTankSensor sensor = new WaterTankSensor();
            PumpController pump = new PumpController();
            WarningSystem warning = new WarningSystem();

            // Промежуточный класс подписывает подписчиков
            WaterMonitor monitor = new WaterMonitor(sensor, pump, warning);

            //Здесь мы генерируем события для разного  уровня воды
            sensor.UpdateWaterLevel(25);
            sensor.UpdateWaterLevel(50);
            sensor.UpdateWaterLevel(90);

        }
    }
}
