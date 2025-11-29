public static class Task1
{
    public static void Run()
    {
        int sideLength;
        Console.WriteLine("Hey,enter side length of a cube: ");
        while (!int.TryParse(Console.ReadLine(), out sideLength))
        {
            Console.WriteLine("Not valid number,please try again: ");
        }
        Console.WriteLine("Now,enter a symbol: ");
        char symbol;
        while (!char.TryParse(Console.ReadLine(), out symbol))
        {
            Console.WriteLine("Not valid symbol,please try again: ");
        }
        printCube(sideLength, symbol);
    }

    static void printCube(int sideLength, char symbol)
    {
        for (int i = 0; i < sideLength; i++)
        {
            Console.WriteLine(new string(symbol, sideLength));
        }
    }
}