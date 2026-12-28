namespace HelloWorld;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!"); //WriteLine -> displays info in the console, auto moves cureser to next line, doesntwait for user input -> equivalent to c++ cout
        Console.ReadLine(); //ReadLine -> Waits for user to enter something, Continues upon user <enter>, returns what user entered, not stored in current implimentation -> equicvalent to c++ cin
    }
}
