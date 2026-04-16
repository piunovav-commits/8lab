using System;
using PrinterSystem.Models;
using PrinterSystem.Mediator;

namespace PrinterSystem.Colleagues
{
    public class Logger : Colleague
    {
        public void WriteMessage(string message)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
        }
    }
}