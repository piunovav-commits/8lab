using System;
using PrinterSystem.Models;
using PrinterSystem.Mediator;

namespace PrinterSystem.Colleagues
{
    public class Dispatcher : Colleague
    {
        public void AddDocumentToQueue(Document doc)
        {
            Console.WriteLine($"[Dispatcher] Пользователь добавил документ '{doc.Title}'");
            doc.AddToQueue();
        }

        public void CommandProcessQueue()
        {
            Console.WriteLine($"[Dispatcher] Пользователь запустил обработку очереди");
            Mediator.Notify(this, "ProcessQueue");
        }
    }
}