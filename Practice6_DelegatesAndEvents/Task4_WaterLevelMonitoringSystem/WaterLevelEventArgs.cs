using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4_WaterLevelMonitoringSystem
{
    // Класс аргументов события, передающий уровень воды подписчикам
    class WaterLevelEventArgs : EventArgs
    {
        // Свойство, содержащее измеренный уровень воды
        public int Level { get; }

        // Конструктор получает уровень воды и сохраняет его
        public WaterLevelEventArgs(int level)
        {
            Level = level;
        }
    }
}
