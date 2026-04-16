using System;
using System.Collections.Generic;
using System.Text;

namespace lab_8
{
    public interface IMediator
    {
        void Notify(Colleague sender, string ev, Document? document = null);
    }

    
    public class PrintSystemMediator : IMediator
    {
        private readonly Printer _printer;
        private readonly PrintQueue _queue;
        private readonly Logger _logger;

        public PrintSystemMediator(Printer printer, PrintQueue queue, Logger logger)
        {
            _printer = printer;
            _queue = queue;
            _logger = logger;

           
            _printer.SetMediator(this);
            _queue.SetMediator(this);
            _logger.SetMediator(this);
        }

        public void Notify(Colleague sender, string ev, Document? document = null)
        {
            switch (ev)
            {
                case "AddToQueue":
                    _queue.EnqueueItem(document!);
                    break;

                case "Enqueued":
                    _logger.WriteMessage($"Документ '{document!.Title}' помещен в очередь.");
                    break;

                case "ProcessQueue":
                    if (_queue.IsEmpty)
                    {
                        _logger.WriteMessage("Очередь пуста.");
                        return;
                    }

                    var next = _queue.DequeueItem();

                    next.SetMediator(this);

                    Notify(next, "RequestPrint", next);
                    break;

                case "RequestPrint":
                    document!.SetState(new PrintingState());
                    _logger.WriteMessage($"Начата печать '{document.Title}'.");

                    _printer.StartPrint(document);
                    break;

                case "PrintSuccess":
                    document!.CompletePrinting();
                    _logger.WriteMessage($"Успешно напечатан '{document.Title}'.");
                    break;

                case "PrintFailed":
                    document!.FailPrinting();
                    _logger.WriteMessage($"ОШИБКА печати '{document.Title}'.");
                    break;

                case "Dequeued":
                    _logger.WriteMessage($"Документ '{document!.Title}' взят из очереди.");
                    break;
            }
        }
    }
}
