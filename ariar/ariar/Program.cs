// See https://aka.ms/new-console-template for more information
string[]compater = new string[5];

for (int i = 0; i < 5; i++)
{
    Console.WriteLine("vared konid gtat compater:{0}",i+1);
    compater[i] = Console.ReadLine();
    
}
long sum = 0;
long[]price = new long[5];
for(int i = 0;i < 5;i++)
{
    Console.WriteLine("gemat:{0}", compater[i]);
    price[i] = long.Parse(Console.ReadLine());
    sum += price[i];
}
Console.WriteLine("sum{0}",sum);