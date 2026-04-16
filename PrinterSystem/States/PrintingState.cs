using System;
using PrinterSystem.Models;

namespace PrinterSystem.States
{
    public class PrintingState : IDocumentState
    {
        public void Print(Document document) =>
            Console.WriteLine($"[State:Printing] Документ '{document.Title}' уже печатается");

        public void AddToQueue(Document document) =>
            Console.WriteLine($"[State:Printing] Нельзя добавить в очередь – документ уже печатается");

        public void CompletePrinting(Document document)
        {
            Console.WriteLine($"[State:Printing] Печать завершена успешно → переход в Done");
            document.SetState(new DoneState());
        }

        public void FailPrinting(Document document)
        {
            Console.WriteLine($"[State:Printing] Ошибка при печати → переход в Error");
            document.SetState(new ErrorState());
        }

        public void Reset(Document document) =>
            Console.WriteLine($"[State:Printing] Нельзя сбросить документ во время печати");
    }
}