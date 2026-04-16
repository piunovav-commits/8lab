using System;
using PrinterSystem.Models;

namespace PrinterSystem.States
{
    public class NewState : IDocumentState
    {
        public void Print(Document document)
        {
            Console.WriteLine($"[State:New] Запрос печати для '{document.Title}' → передаём посреднику");
            document.NotifyMediator("RequestPrint", document);
        }

        public void AddToQueue(Document document)
        {
            Console.WriteLine($"[State:New] Добавление '{document.Title}' в очередь");
            document.NotifyMediator("AddToQueue", document);
        }

        public void CompletePrinting(Document document) =>
            Console.WriteLine($"[State:New] Невозможно завершить печать – документ не печатается");

        public void FailPrinting(Document document) =>
            Console.WriteLine($"[State:New] Невозможно зафиксировать ошибку – документ не печатается");

        public void Reset(Document document) =>
            Console.WriteLine($"[State:New] Документ уже в состоянии New, сброс не требуется");
    }
}