public static class Task4
{
    public static void Run()
    {
        WebSite site = new WebSite("Google", "https://google.com", "Search engine", "8.8.8.8");
        site.printInformation();
        WebSite newSite = new WebSite();
        newSite.inputInformation();
        newSite.printInformation();
    }

    public class WebSite
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public string Description { get; set; }
        public string IpAddress { get; set; }

        public WebSite(string name, string url, string description, string ipAddress)
        {
            Name = name;
            Url = url;
            Description = description;
            IpAddress = ipAddress;
        }

        public WebSite()
        {
            Name = "NONE";
            Url = "NONE";
            Description = "NONE";
            IpAddress = "NONE";
        }

        public void printInformation()
        {
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("URL: " + Url);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("IP Address: " + IpAddress);
        }

        public void inputInformation()
        {
            Console.Write("Enter a name for a website: ");
            Name = Console.ReadLine();
            Console.Write("Enter a URL for a website: ");
            Url = Console.ReadLine();
            Console.Write("Enter a description for a website: ");
            Description = Console.ReadLine();
            Console.Write("Enter an IP Address for a website: ");
            IpAddress = Console.ReadLine();
        }
    }

}
