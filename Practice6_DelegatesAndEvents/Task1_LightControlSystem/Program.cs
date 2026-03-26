using Task1_LightControlSystem;

namespace Task1_LightControlSystem
{
    internal class Program
    {
        //Тема: «Делегаты, события»

        //Задание 1: Создание собственного делегата
        //Требования:
        //В каждой задаче необходимо создать пользовательский делегат.
        //Должно быть два класса с методами, которые будут обработчиками делегата.
        //Необходимо продемонстрировать работу с методами через делегат.
        //Уровень сложности: 3.

        //11. Делегат для управления светом
        //Создайте делегат LightControl, который включает и выключает свет.
        //Создайте классы RoomLight и StreetLight, которые управляют освещением в комнате и на улице.
        //Продемонстрируйте работу через делегат.
        static void Main(string[] args)
        {

            RoomLight room = new RoomLight();
            StreetLight street = new StreetLight();

            LightControl roomOn = room.TurnOn;
            LightControl roomOff = room.TurnOff;

            LightControl streetOn = street.TurnOn;
            LightControl streetOff = street.TurnOff;

            roomOn();
            roomOff();
            streetOn();
            streetOff();
        }
    }
}
