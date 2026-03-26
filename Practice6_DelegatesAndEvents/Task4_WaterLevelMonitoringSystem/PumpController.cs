using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4_WaterLevelMonitoringSystem
{
    // 3. Подписчик 1 — управление насосом
    class PumpController
    {
       //Задача данного класса — реагировать на изменение уровня воды, когда датчик(WaterTankSensor) генерирует событие.
        // Обработчик события изменения уровня воды
        public void OnWaterLevelChanged(object sender, WaterLevelEventArgs e)
            //Метод OnWaterLevelChanged — это обработчик события.

            //Он проверяет уровень воды и решает:

            //если уровень низкий - включить насос
            //если нормальный - выключить насос
        {
            // Если уровень ниже 30 — включаем насос
            if (e.Level < 30) //Когда датчик вызывает событие WaterLevelChanged, этот класс получает уведомление.
            {
                Console.WriteLine("[Pump] Уровень низкий — насос включён.");
            }
            // Иначе — выключаем
            else
            {
                Console.WriteLine("[Pump] Уровень нормальный — насос выключен.");
            }
        }
    }
}
