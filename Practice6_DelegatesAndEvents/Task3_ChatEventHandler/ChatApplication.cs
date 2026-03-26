using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_ChatEventHandler
{
    // 2. Класс‑издатель
    class ChatApplication
    {
        // Здесь мы создаём событие на основе пользовательского делегата
        public event MessageHandler MessageReceived;

        // Метод, который "получает" новое сообщение
        public void ReceiveMessage(string message)
        {
            //[Chat] Это обычный текст, который выводится в консоль.
            Console.WriteLine($"[Chat] Новое сообщение: {message}");

            // Генерация события
            MessageReceived?.Invoke(message);  //MessageReceived — это список подписчиков, которые хотят получить уведомление.  Invoke — это вызов всех методов, которые подписаны на событие.
            // то произойдёт при вызове события
            //Когда в издателе выполняется:

            //MessageReceived?.Invoke(message);
            //то вызываются все методы, которые были подписаны:

            //notifier.ShowPopup(message)

            //sound.PlaySound(message)

            //То есть:

            //сначала появится всплывающее уведомление
            //затем прозвучит звуковой сигнал
            //И всё это происходит автоматически, без прямого вызова этих методов.
        }
    }
}
