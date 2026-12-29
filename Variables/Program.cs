namespace Variables
{
    class Program
    {
        static void Main(string[] args)
        {
            //integer var
            // int x;
            // int y;
            // x=7;
            // y=x+3;
            // Console.WriteLine(y);
            // Console.ReadLine();

            //string var
            Console.WriteLine("What is your name?");
            Console.WriteLine("Type in your first name: ");
            string myFirstName;
            myFirstName=Console.ReadLine();
            // string myLastName;
            // Console.WriteLine("Type in your last name: ");
            // myLastName=Console.ReadLine();
            Console.WriteLine("Type in your last name: ");
            string myLastName=Console.ReadLine();
            Console.WriteLine("Hello, "+myFirstName+" "+myLastName);
        }
    }
}