int month = 0, pont;
int score = 5;


month = int.Parse(Console.ReadLine());
Console.Clear();
for (int i = 0; i < 5; i++)
{
    Console.Write("your guess?");
    guess = int.Parse(Console.ReadLine());
    if (pont == month)  
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("you win ");
        Console.WriteLine("your score: {0}", score);
        break;
    }
    else  
    {
        score -= 1;
        Console.WriteLine("try again"); 
    }
}
