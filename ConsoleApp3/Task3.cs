public static class Task3
{
    public static void Run()
    {
        List<int> originalArray = new List<int>();
        while (true)
        {
            Console.WriteLine("Enter an element for array('!' if stop): ");
            string number =  Console.ReadLine();
            if (number == "!") break;
            if (int.TryParse(number, out int parsed)) originalArray.Add(parsed);
            else Console.WriteLine("Invalid input");
        }

        List<int> arrayForFilter = new List<int>();
        while (true)
        {
            Console.WriteLine("Enter an element for filter array('!' if stop): ");
            string number = Console.ReadLine();
            if (number == "!") break;
            if(int.TryParse(number,out int parsed)) arrayForFilter.Add(parsed);
            else Console.WriteLine("Invalid input");
        }

        List<int> finalArray = filterArray(originalArray, arrayForFilter);
        foreach(int n in finalArray)
        {
            Console.Write(n + " ");
        }

    }

    static List<int> filterArray(List<int> originalArray, List<int> arrayForFilter)
    {
        List<int> finalArray = new List<int>();
        for (int i = 0; i < originalArray.Count; i++)
        {
            if (!arrayForFilter.Contains(originalArray[i]))
            {
                finalArray.Add(originalArray[i]);
            }
        }
        return finalArray;
    }
}