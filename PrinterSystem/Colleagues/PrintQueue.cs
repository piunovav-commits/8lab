using System;
using System.Collections.Generic;
using PrinterSystem.Models;
using PrinterSystem.Mediator;

namespace PrinterSystem.Colleagues
{
    public class PrintQueue : Colleague
    {
        private readonly Queue<Document> queue = new Queue<Document>();

        public void EnqueueItem(Document document)
        {
            queue.Enqueue(document);
            Console.WriteLine($"[Queue] Документ '{document.Title}' добавлен в очередь (всего {queue.Count})");
            Mediator?.Notify(this, "Enqueued", document);
        }

        public Document? DequeueItem()
        {
            if (queue.Count == 0) return null;
            var doc = queue.Dequeue();
            Console.WriteLine($"[Queue] Документ '{doc.Title}' извлечён из очереди (осталось {queue.Count})");
            return doc;
        }

        public bool IsEmpty => queue.Count == 0;
    }
}