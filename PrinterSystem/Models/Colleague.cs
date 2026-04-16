using PrinterSystem.Mediator;

namespace PrinterSystem.Models
{
    public abstract class Colleague
    {
        protected IMediator? Mediator { get; private set; }
        public void SetMediator(IMediator mediator) => Mediator = mediator;
    }
}