// See https://aka.ms/new-console-template for more information
using System.Net;

string[] nom = new string[10];

for (int i = 0; i < 10; i++)
{
    Console.Write("name dars ra vared konid{0}:", i + 1);
    nom[i] = Console.ReadLine();

}
long sum = 0;
long[] price = new long[10];
for (int i = 0; i < 10; i++)
{
    Console.Write("nomre ra vared konid({0}):", nom[i]);
    price[i] = long.Parse(Console.ReadLine());
    sum += price[i];
}
Console.Clear();
Console.Write(" dars ra bray moshyedi entekab konid: ");
string item = Console.ReadLine();
for (int i = 0;i < nom.Length; i++)
{
    if (item == nom[i])
    {
        
        Console.Write("{0}found in {1}",item,nom); 
        break;
    }
}

Console.ReadKey();