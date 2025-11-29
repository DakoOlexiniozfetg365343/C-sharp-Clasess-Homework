public static class Task2
{
    public static void Run()
    {
        Console.WriteLine("Hi,enter your number: ");
        string s = Console.ReadLine();
        if (isPalindrom(s))
        {
            Console.WriteLine("It is a palindrome");
        }
        else
        {
            Console.WriteLine("It is not a palindrome");
        }
    }

    static bool isPalindrom(string s)
    {
        s = s.Trim();
        string f = "";
        
        for (int i = s.Length - 1;i >= 0; i--)
        {
            f += s[i];
        }
        
        return f == s;

    }
}