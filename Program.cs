// See https://aka.ms/new-console-template for more information
Console.WriteLine("Är det fint väder?");
string str = Console.ReadLine();
if (str == "j" || str == "J")
{
    Console.WriteLine("Vi går på picknick!");
}
else if (str == "n" || str == "N")
{

    Console.WriteLine("Vi stannar inne och läser en bok");
}
else 
    Console.WriteLine("Jag förstå inte");

