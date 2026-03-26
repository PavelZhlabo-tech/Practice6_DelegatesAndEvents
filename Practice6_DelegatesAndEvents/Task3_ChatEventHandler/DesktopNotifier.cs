using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_ChatEventHandler
{
    // 3. Подписчик номер 1 — показывает всплывающее окно
    class DesktopNotifier
    {
        public void ShowPopup(string message)
        {
            Console.WriteLine($"[DesktopNotifier] Всплывающее уведомление: {message}");
        }
    }
}
