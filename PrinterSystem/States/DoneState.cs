using System;
using PrinterSystem.Models;

namespace PrinterSystem.States
{
    public class DoneState : IDocumentState
    {
        public void Print(Document document) =>
            Console.WriteLine($"[State:Done] Документ '{document.Title}' уже напечатан, повторная печать невозможна");

        public void AddToQueue(Document document) =>
            Console.WriteLine($"[State:Done] Нельзя добавить в очередь – документ уже напечатан");

        public void CompletePrinting(Document document) =>
            Console.WriteLine($"[State:Done] Документ уже в финальном состоянии Done");

        public void FailPrinting(Document document) =>
            Console.WriteLine($"[State:Done] Невозможно – документ уже напечатан");

        public void Reset(Document document) =>
            Console.WriteLine($"[State:Done] Финальное состояние, сброс невозможен");
    }
}