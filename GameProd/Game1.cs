using System;
class OutputClass
{
    string myString;
    public OutputClass(string inputString)
    {
        Console.WriteLine("Constructor");
        Console.WriteLine("LoveDG");
        myString = inputString;
    }
    public void printString()
    {
        
    }
    ~OutputClass()
    {
    }
}
class ExampleClass
{
    public static void Main()
    {
        OutputClass outCl = new OutputClass("This is printed by the output class.");
        outCl.printString();
        Console.ReadLine();
    }
}
