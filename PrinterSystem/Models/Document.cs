using PrinterSystem.States;
using PrinterSystem.Mediator;

namespace PrinterSystem.Models
{
    public class Document : Colleague
    {
        public string Title { get; }
        private IDocumentState State { get; set; }

        public Document(string title)
        {
            Title = title;
            State = new NewState();
        }

        public void SetState(IDocumentState state) => State = state;

        // Публичный метод для отправки уведомлений через посредника (доступен состояниям)
        public void NotifyMediator(string ev, Document? doc = null) => Mediator?.Notify(this, ev, doc ?? this);

        public void Print() => State.Print(this);
        public void AddToQueue() => State.AddToQueue(this);
        public void CompletePrint() => State.CompletePrinting(this);
        public void FailPrinting() => State.FailPrinting(this);
        public void Reset() => State.Reset(this);
    }
}