using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1_LightControlSystem
{
    // Здесь мы создаём класс RoomLight для управления светом в комнате
    class RoomLight
    {
        public void TurnOn() => Console.WriteLine("Комнатный свет включён.");
        public void TurnOff() => Console.WriteLine("Комнатный свет выключен.");
    }
}
