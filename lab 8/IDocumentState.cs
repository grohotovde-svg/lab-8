using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace lab_8
{
    public interface IDocumentState
    {
        void Print(Document document);
        void AddToQueue(Document document);
        void CompletePrinting(Document document);
        void FailPrinting(Document document);
        void Reset(Document document);
    }

    
    public class NewState : IDocumentState
    {
        public void Print(Document document)
        {
            Console.WriteLine("[FSM: New] Нельзя печатать напрямую. Сначала добавьте в очередь.");
        }

        public void AddToQueue(Document document)
        {
           
            document.NotifyMediator("AddToQueue");
        }

        public void CompletePrinting(Document document)
            => Console.WriteLine("[FSM: New] Нельзя завершить печать — она не начиналась.");

        public void FailPrinting(Document document)
            => Console.WriteLine("[FSM: New] Ошибка печати невозможна — печать не начиналась.");

        public void Reset(Document document)
            => Console.WriteLine("[FSM: New] Reset не нужен — документ уже New.");
    }

    
    public class PrintingState : IDocumentState
    {
        public void Print(Document document)
            => Console.WriteLine("[FSM: Printing] Документ уже печатается.");

        public void AddToQueue(Document document)
            => Console.WriteLine("[FSM: Printing] Нельзя добавить в очередь — идёт печать.");

        public void CompletePrinting(Document document)
        {
            document.SetState(new DoneState());
            Console.WriteLine("[FSM: Printing -> Done] Печать успешно завершена.");
        }

        public void FailPrinting(Document document)
        {
            document.SetState(new ErrorState());
            Console.WriteLine("[FSM: Printing -> Error] Произошла ошибка печати.");
        }

        public void Reset(Document document)
            => Console.WriteLine("[FSM: Printing] Нельзя сделать Reset во время печати.");
    }

    
    public class DoneState : IDocumentState
    {
        public void Print(Document document)
            => Console.WriteLine("[FSM: Done] Документ уже напечатан (финальное состояние).");

        public void AddToQueue(Document document)
            => Console.WriteLine("[FSM: Done] Нельзя добавить в очередь — документ напечатан (final).");

        public void CompletePrinting(Document document)
            => Console.WriteLine("[FSM: Done] Уже завершено.");

        public void FailPrinting(Document document)
            => Console.WriteLine("[FSM: Done] Ошибка невозможна — документ уже напечатан.");

        public void Reset(Document document)
            => Console.WriteLine("[FSM: Done] Reset запрещён — финальное состояние.");
    }

    
    public class ErrorState : IDocumentState
    {
        public void Print(Document document)
            => Console.WriteLine("[FSM: Error] Печать невозможна. Сначала Reset.");

        public void AddToQueue(Document document)
            => Console.WriteLine("[FSM: Error] Нельзя добавить в очередь из Error. Сначала Reset.");

        public void CompletePrinting(Document document)
            => Console.WriteLine("[FSM: Error] Нельзя завершить — ошибка не устранена.");

        public void FailPrinting(Document document)
            => Console.WriteLine("[FSM: Error] Документ уже в состоянии ошибки.");

        public void Reset(Document document)
        {
            document.SetState(new NewState());
            Console.WriteLine("[FSM: Error -> New] Документ сброшен и готов к повторной печати.");
        }
    }

    
    public class PrintQueue : Colleague
    {
        private readonly Queue<Document> _queue = new();

        public bool IsEmpty => _queue.Count == 0;

        public void EnqueueItem(Document document)
        {
            _queue.Enqueue(document);
            Mediator!.Notify(this, "Enqueued", document);
        }

        public Document DequeueItem()
        {
            var doc = _queue.Dequeue();
            Mediator!.Notify(this, "Dequeued", doc);
            return doc;
        }
    }

    
    public class Logger : Colleague
    {
        public void WriteMessage(string message)
        {
            Console.WriteLine($"[LOG] {message}");
        }
    }

    
    public class Printer : Colleague
    {
        
        public string? FailOnTitle { get; set; }

        public void StartPrint(Document document)
        {
            Console.WriteLine($"[Printer] Печать '{document.Title}'...");

            if (FailOnTitle != null && document.Title == FailOnTitle)
            {
                
                FailOnTitle = null;

                Mediator!.Notify(this, "PrintFailed", document);
            }
            else
            {
                Mediator!.Notify(this, "PrintSuccess", document);
            }
        }
    }

  
    public class Dispatcher : Colleague
    {
        public void CommandProcessQueue()
        {
            Mediator!.Notify(this, "ProcessQueue", null);
        }
    }

}
