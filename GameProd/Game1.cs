using System;
class OutputClass
{
    string myString;
    public OutputClass(string inputString)
    {
        Console.WriteLine("Constructor");
        myString = inputString;
    }
    public void printString()
    {
        Console.WriteLine("{0}", myString);
    }
    ~OutputClass()
    {
    }
}
class ExampleClass
{
    public static void Main()
    {
        
    }
}
