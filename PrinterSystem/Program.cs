using System;
using PrinterSystem.Models;
using PrinterSystem.Colleagues;
using PrinterSystem.Mediator;

namespace PrinterSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Система управления очередью печати (State + Mediator) ===\n");

            var printer = new Printer();
            var queue = new PrintQueue();
            var logger = new Logger();
            var dispatcher = new Dispatcher();

            var mediator = new PrintSystemMediator(printer, queue, logger, dispatcher);

            var doc1 = new Document("Отчёт_2025.pdf");
            var doc2 = new Document("Фото_отпуск.jpg");
            var doc3 = new Document("Контракт.doc");

            doc1.SetMediator(mediator);
            doc2.SetMediator(mediator);
            doc3.SetMediator(mediator);

            Console.WriteLine("\n--- Добавление документов в очередь ---");
            dispatcher.AddDocumentToQueue(doc1);
            dispatcher.AddDocumentToQueue(doc2);
            dispatcher.AddDocumentToQueue(doc3);

            Console.WriteLine("\n--- Запуск печати (успешный сценарий) ---");
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\n--- Имитация ошибки принтера для следующего документа ---");
            printer.SimulateFailure = true;
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\n--- Восстановление документа после ошибки ---");
            Console.WriteLine("Сброс состояния документа 'Фото_отпуск.jpg'...");
            doc2.Reset();
            Console.WriteLine("Повторное добавление в очередь...");
            dispatcher.AddDocumentToQueue(doc2);

            Console.WriteLine("\n--- Повторная печать (успешно) ---");
            printer.SimulateFailure = false;
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\n--- Печать последнего документа ---");
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\n--- Проверка финального состояния (Done) ---");
            Console.WriteLine("Попытка добавить уже напечатанный doc1 в очередь:");
            dispatcher.AddDocumentToQueue(doc1);

            Console.WriteLine("\n--- Завершение работы системы ---");
        }
    }
}