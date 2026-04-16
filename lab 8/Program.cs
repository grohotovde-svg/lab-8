namespace lab_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            var printer = new Printer();
            var queue = new PrintQueue();
            var logger = new Logger();
            var dispatcher = new Dispatcher();

            var mediator = new PrintSystemMediator(printer, queue, logger);

            
            dispatcher.SetMediator(mediator);

            
            var doc1 = new Document("Doc #1: Report.pdf");
            var doc2 = new Document("Doc #2: Statement.docx");
            var doc3 = new Document("Doc #3: Invoice.xlsx");

            
            doc1.SetMediator(mediator);
            doc2.SetMediator(mediator);
            doc3.SetMediator(mediator);

            
            doc1.AddToQueue();
            doc2.AddToQueue();
            doc3.AddToQueue();

            Console.WriteLine();
            Console.WriteLine("=== СЦЕНАРИЙ 1/2: печать очереди, имитация ошибки на doc2 ===");

            
            printer.FailOnTitle = doc2.Title;

            
            dispatcher.CommandProcessQueue(); // doc1
            dispatcher.CommandProcessQueue(); // doc2 -> ошибка
            dispatcher.CommandProcessQueue(); // doc3

            Console.WriteLine();
            Console.WriteLine("=== СЦЕНАРИЙ 2: восстановление после ошибки и повторная печать doc2 ===");

            
            doc2.Reset();
            doc2.AddToQueue();

            
            dispatcher.CommandProcessQueue();

            Console.WriteLine();
            Console.WriteLine("=== СЦЕНАРИЙ 3: проверка финального состояния (Done) ===");
            doc2.AddToQueue(); 
            doc2.Reset();      

            Console.WriteLine("\nНажмите Enter для выхода...");
            Console.ReadLine();
        }
    }
}
