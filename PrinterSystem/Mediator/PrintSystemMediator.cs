using System;
using PrinterSystem.Models;
using PrinterSystem.Colleagues;
using PrinterSystem.States;

namespace PrinterSystem.Mediator
{
    public class PrintSystemMediator : IMediator
    {
        private readonly Printer printer;
        private readonly PrintQueue queue;
        private readonly Logger logger;
        private readonly Dispatcher dispatcher;

        public PrintSystemMediator(Printer printer, PrintQueue queue, Logger logger, Dispatcher dispatcher)
        {
            this.printer = printer;
            this.queue = queue;
            this.logger = logger;
            this.dispatcher = dispatcher;

            printer.SetMediator(this);
            queue.SetMediator(this);
            logger.SetMediator(this);
            dispatcher.SetMediator(this);
        }

        public void Notify(Colleague sender, string ev, Document? document = null)
        {
            switch (ev)
            {
                case "AddToQueue":
                    if (document != null) queue.EnqueueItem(document);
                    break;
                case "Enqueued":
                    logger.WriteMessage($"Документ '{document?.Title}' помещён в очередь.");
                    break;
                case "RequestPrint":
                    if (document != null)
                    {
                        document.SetState(new PrintingState());
                        logger.WriteMessage($"Начало печати документа '{document.Title}'.");
                        printer.StartPrint(document);
                    }
                    break;
                case "ProcessQueue":
                    if (queue.IsEmpty)
                    {
                        logger.WriteMessage("Очередь пуста, печать не требуется.");
                        return;
                    }
                    var nextDoc = queue.DequeueItem();
                    if (nextDoc != null)
                    {
                        nextDoc.SetMediator(this);
                        nextDoc.Print();
                    }
                    break;
                case "PrintSuccess":
                    if (document != null)
                    {
                        document.CompletePrint();
                        logger.WriteMessage($"Успешно напечатан документ '{document.Title}'.");
                    }
                    break;
                case "PrintFailed":
                    if (document != null)
                    {
                        document.FailPrinting();
                        logger.WriteMessage($"ОШИБКА печати документа '{document.Title}'.");
                    }
                    break;
                default:
                    logger.WriteMessage($"Получено неизвестное событие '{ev}' от {sender.GetType().Name}");
                    break;
            }
        }
    }
}