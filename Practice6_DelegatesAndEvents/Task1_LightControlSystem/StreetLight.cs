using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1_LightControlSystem
{
    // Здесь мы создаём класс  StreetLight с методами для управления светом на улице
    class StreetLight
    {
        public void TurnOn() => Console.WriteLine("Уличный свет включён."); //=> — это сокращённая форма записи, а фигурные скобки { }
                                                                            //просто заменяются стрелкой, если тело метода состоит из одного выражения.
        public void TurnOff() => Console.WriteLine("Уличный свет выключен.");
    }
}
