using System;

namespace Task3_ChatEventHandler
{
    internal class Program
    {
        // Задание 3: Реализация паттерна  "Издатель - Подписчик"
        // (пользовательский делегат)
        // Требования:
        // Реализовать паттерн "Издатель - Подписчик" с пользовательским делегатом.
        // В каждой задаче должен быть класс-издатель с событием, основанным на
        // пользовательском делегате.
        // Два класса-подписчика, которые обрабатывают событие.
        //Уровень сложности: 3.

        //11.Уведомление о новых сообщениях
        //Создайте класс ChatApplication, который генерирует событие MessageReceived.
        //Два подписчика: DesktopNotifier(показывает всплывающее окно) и SoundAlert(издаёт
        //звуковой сигнал).
        static void Main(string[] args)
        {
            ChatApplication chat = new ChatApplication(); //chat - это объект класса ChatApplication

            DesktopNotifier notifier = new DesktopNotifier();
            SoundAlert sound = new SoundAlert();

            // Подписываем обработчики на событие
            chat.MessageReceived += notifier.ShowPopup;

            //событие — это список подписчиков
            //Событие MessageReceived внутри себя хранит список методов, которые должны быть вызваны.

            //Когда ты пишешь:

            //+= notifier.ShowPopup;
            //ты добавляешь метод в этот список.


            chat.MessageReceived += sound.PlaySound;

            // Генерируем событие
            chat.ReceiveMessage("Приветсвую тебя на нашем курсе");
            chat.ReceiveMessage("На курсе по изучении Джава будет 20 теоретических тем и 80 практических занятий");
            chat.ReceiveMessage("Удачи в прохождении");
        }
    }
}
