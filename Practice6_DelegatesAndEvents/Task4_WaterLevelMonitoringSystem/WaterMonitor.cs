using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4_WaterLevelMonitoringSystem
{
    // 5. Промежуточный класс
    class WaterMonitor
    {
        //— это конструктор класса WaterMonitor. 
        //конструктор принимает готовый объект датчика(sensor)
        //принимает готовый объект насоса(pump)
        //принимает готовый объект системы предупреждений(warning)
        public WaterMonitor(WaterTankSensor sensor, PumpController pump, WarningSystem warning)
        {
            // Подписываем подписчиков
            sensor.WaterLevelChanged += pump.OnWaterLevelChanged;  //Когда уровень воды изменится — вызвать метод OnWaterLevelChanged у объекта pump
            sensor.WaterLevelChanged += warning.OnWaterLevelChanged;
        }
    }
}
