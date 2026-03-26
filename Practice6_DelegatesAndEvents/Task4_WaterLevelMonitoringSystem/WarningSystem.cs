using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Task4_WaterLevelMonitoringSystem
{
    // 4. Подписчик 2 — система предупреждений о заполнении резервуара водой
    class WarningSystem
    {
        //Это метод‑обработчик события.
        //В двух словах:
        //sender — объект, который вызвал событие (датчик).

        //e — данные события (в твоём случае уровень воды).

        //Этот метод автоматически вызывается, когда происходит событие WaterLevelChanged.
        public void OnWaterLevelChanged(object sender, WaterLevelEventArgs e)
            //Это метод, который будет выполнен, когда изменится уровень воды.
        {
            if (e.Level > 80)
                //e — это объект WaterLevelEventArgs, который пришёл из события.

                //Level — это свойство, где хранится текущий уровень воды.
            {
                Console.WriteLine("[Warning] ВНИМАНИЕ! Резервуар почти переполнен!");
            }
        }
    }
}
