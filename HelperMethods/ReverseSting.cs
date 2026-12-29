public static class Helper
{
    // public static void ReverseString(string message)
    // {
    //     char[] messageArr=message.ToCharArray();
    //     Array.Reverse(messageArr);
    //     foreach(char item in messageArr)
    //     {
    //         Console.Write(item);
    //     }
    //     Console.Write(" ");
    // }
    public static string ReverseString(string message)
    {
        char[] messageArr=message.ToCharArray();
        Array.Reverse(messageArr);
        
        return String.Concat(messageArr);
    }
}