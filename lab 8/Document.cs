using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace lab_8
{
    public class Document : Colleague
    {
        public string Title { get; }
        public IDocumentState State { get; private set; }

        public Document(string title)
        {
            Title = title;
            State = new NewState();
        }

        
        public void SetState(IDocumentState state) => State = state;

        
        public void Print() => State.Print(this);
        public void AddToQueue() => State.AddToQueue(this);
        public void CompletePrinting() => State.CompletePrinting(this);
        public void FailPrinting() => State.FailPrinting(this);
        public void Reset() => State.Reset(this);

        
        public void NotifyMediator(string ev)
        {
            if (Mediator == null)
                throw new InvalidOperationException("Mediator is not set for Document.");

            Mediator.Notify(this, ev, this);
        }
    }
}
