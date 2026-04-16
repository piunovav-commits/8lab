using System;
using PrinterSystem.Models;

namespace PrinterSystem.States
{
    public class ErrorState : IDocumentState
    {
        public void Print(Document document) =>
            Console.WriteLine($"[State:Error] Печать невозможна. Сначала выполните Reset");

        public void AddToQueue(Document document) =>
            Console.WriteLine($"[State:Error] Нельзя добавить в очередь. Сначала выполните Reset");

        public void CompletePrinting(Document document) =>
            Console.WriteLine($"[State:Error] Ошибка не устранена");

        public void FailPrinting(Document document) =>
            Console.WriteLine($"[State:Error] Документ уже в состоянии ошибки");

        public void Reset(Document document)
        {
            Console.WriteLine($"[State:Error] Сброс документа → переход в New");
            document.SetState(new NewState());
        }
    }
}