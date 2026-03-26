using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3_ChatEventHandler;

namespace Task3_ChatEventHandler
{
    // 4. Подписчик номер 2 — проигрывает звук
    class SoundAlert
    {
        public void PlaySound(string message)
        {
            Console.WriteLine($"[SoundAlert] *Звуковой сигнал* Сообщение: {message}");
        }
    }
}
