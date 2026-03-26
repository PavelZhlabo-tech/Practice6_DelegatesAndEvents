using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Task4_WaterLevelMonitoringSystem
{
    // Класс-издатель
    class WaterTankSensor
    {
        // Событие изменения уровня воды
        public event EventHandler<WaterLevelEventArgs> WaterLevelChanged;

        // Метод обновления уровня воды
        public void UpdateWaterLevel(int level)
        {
            Console.WriteLine($"[Sensor] Текущий уровень воды: {level}");

            // Вызов события (если есть подписчики)
            WaterLevelChanged?.Invoke(this, new WaterLevelEventArgs(level));
        }
    }
}
