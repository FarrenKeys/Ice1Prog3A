namespace prjComputer;

    class Program 
    {
        static void Main(string[] args)
        {
           // this is where we ask the class for the instance 
           Printer myOrder = Printer.getInstance();

           myOrder.setPrinter("Farren");

           // my order 2 is not a new lunch; it is just another pointer to the first one 

           Printer myOrder2 = Printer.getInstance();
           myOrder2.setPrinter("Farren Keys");

           // my order 3 still points to that same single instance
           Printer myOrder3 = Printer.getInstance();

           //this proves there is only one instance 
           Console.WriteLine(myOrder3.getPrinter()); 
        }
        
}