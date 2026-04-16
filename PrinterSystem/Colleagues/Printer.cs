using System;
using PrinterSystem.Models;
using PrinterSystem.Mediator;

namespace PrinterSystem.Colleagues
{
    public class Printer : Colleague
    {
        public bool SimulateFailure { get; set; } = false;

        public void StartPrint(Document document)
        {
            Console.WriteLine($"[Printer] Физическая печать '{document.Title}'...");
            if (SimulateFailure)
            {
                SimulateFailure = false;
                Console.WriteLine($"[Printer] Произошла ошибка при печати!");
                Mediator.Notify(this, "PrintFailed", document);
            }
            else
            {
                Console.WriteLine($"[Printer] Печать успешно завершена.");
                Mediator.Notify(this, "PrintSuccess", document);
            }
        }
    }
}