// See https://aka.ms/new-console-template for more information
using System.Net.Sockets;

Console.WriteLine("Hello, World!");

float sum = 0 , avg = 0 , grad = 0  ;
for (int i = 1; i<=10 ; i++)
   
{
    
    Console.Write("ples Eenter number {0}:", i);
    
    if (float.TryParse(Console.ReadLine(), out grad))
    {
        if (grad >= 0 && grad <= 20)
        {
            
            sum += grad;
        }
        else
        {
            Console.WriteLine(" nomri baiad bin 0 ta 20 bashat.");
        }
    }
    else
    {
        Console.WriteLine(" vrodi namtbar hast lotfan adad varid konid");
    }

    sum = sum += grad;

    
}

avg=sum/10;
Console.WriteLine("sum={0}_,_avg{1}",sum,avg);

Console.ReadKey();

