Console.WriteLine("The name game");
Console.Write("What is your first name? ");
string firstname=Console.ReadLine();
Console.Write("What is your last name? ");
string lastname=Console.ReadLine();
Console.Write("In what city were you born? ");
string city=Console.ReadLine();

// char[] firstNameArr=firstname.ToCharArray();
// Array.Reverse(firstNameArr);
// char[] lastNameArr=lastname.ToCharArray();
// Array.Reverse(lastNameArr);
// char[] cityArr=city.ToCharArray();
// Array.Reverse(cityArr);
// string res="";
// foreach(char item in firstNameArr)
// {
//     res+=item;
// }
// res+=" ";
// foreach(char item in lastNameArr)
// {
//     res+=item;
// }
// res+=" ";
// foreach(char item in cityArr)
// {
//     res+=item;
// }
// Console.WriteLine("Results: "+res);

//shortened by using helper
Console.WriteLine("Results: ");
// Helper.ReverseString(firstname);
// Helper.ReverseString(lastname);
// Helper.ReverseString(city);
string reversedName=Helper.ReverseString(firstname);
string reversedLastName=Helper.ReverseString(lastname);
string reversedCity=Helper.ReverseString(city);
Console.Write(String.Format("{0} {1} {2}",reversedName,reversedLastName,reversedCity));