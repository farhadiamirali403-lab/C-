// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

int sum = 0, minute;

for  (int i = 1; i < 8; i++)
{
    Console.WriteLine("please rete the day{0}enter in minutes:",i);
    minute=int.Parse(Console.ReadLine());
    sum=sum+minute;
}
Console.WriteLine("you studied for {0} minutes a week",sum);