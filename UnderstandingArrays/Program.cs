//int arrs

// int[] numbers=new int[5];
// numbers[0]=4;
// numbers[1]=8;
// numbers[2]=15;
// numbers[3]=16;
// numbers[4]=23;
// Console.WriteLine(numbers[1]); //print second el
// Console.WriteLine("size of arr: "+numbers.Length);
// Console.ReadLine();

//simplify
// int[] numbers=new int[] {4,8,15,16,23};

//string arrs
// string[] names=new string[] {"eddie", "Alex", "Michael","David"}; //will auto detect size
// for(int i=0; i<names.Length; i++){
//     Console.WriteLine(names[i]);
// }
// Console.ReadLine();

//simplify
// foreach(string name in names)
// {
//     Console.WriteLine(name);
// }
// Console.ReadLine();

string zig="You can get what you want out of life if you help enough other people get what they want.";
char[] charArr=zig.ToCharArray();
Array.Reverse(charArr);
foreach(char zigzag in charArr)
{
    Console.WriteLine(zigzag);
}
Console.ReadLine();