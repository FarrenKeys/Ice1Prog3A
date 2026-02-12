using System;

namespace prjComputer
{
    public class Printer
    {
       // a static variable to hold the one and only instance of this class
       // static means it belongs to the class itself, not a specific object

       private static Printer instance;

       private string printDoc = "";

       // a private constructor 
       //this is the "secret sauce." It prevents othe classes from using the new Lunch() and creating multiple different lunches

       private Printer()
        {
            printDoc = "Egg on the floor";
        }  

        //this is the global access point
        /*
        the method below checks if the instance exists BUT if it does not exist, it will create one 
        */

        public static Printer getInstance()
        {
            if (instance == null)
            {
                instance = new Printer();
            }
            return instance;
        }
        
        //just your normal norms of getter and setter methods 

        public void setPrinter(string order)
        {
            this.printDoc = order;
        }

        public string getPrinter()
        {
            return this.printDoc;
        }
    }
}



