    public static class Task5
    {
        public static void Run()
        {
            Magazine myMagazine = new Magazine();
            myMagazine.inputInformation();
            myMagazine.printInformation();
            Magazine myMagazine2 = new Magazine("Tits and boobs",
                2000,"Something special","+380667635479","sashadako@gmail.com");
            myMagazine2.printInformation();
        }

        public class Magazine
        {
            private int _yearOfPublishing;
            private string _phoneNumber;
            private string _emailOfMagazine;
            
            
            public string NameOfMagazine { get; set; }

            public int YearOfPublishing
            {
                get => _yearOfPublishing;
                set
                {
                    if (value <= DateTime.Now.Year && value > 0) _yearOfPublishing = value;
                    else Console.WriteLine("Invalid year of publishing!");
                }
            }

            public string MagazineDescription { get; set; }

            public string PhoneNumber
            {
                get => _phoneNumber;

                set
                {
                    if (!string.IsNullOrWhiteSpace(value) && value.Length >= 10 && value.StartsWith('+')) _phoneNumber = value;
                    else Console.WriteLine("Invalid phone number format!");
                }
            }

            public string EmailOfMagazine
            {
                get => _emailOfMagazine;
                set
                {
                    if(!string.IsNullOrWhiteSpace(value) && value.Contains('@')) _emailOfMagazine = value;
                    else Console.WriteLine("Invalid email format!");
                }
            }

            public Magazine(){}
            

            public Magazine(string name, int year, string description, string phone,string email)
            {
                NameOfMagazine = name;
                YearOfPublishing = year;
                MagazineDescription = description;
                PhoneNumber = phone;
                EmailOfMagazine = email;
            }

            public void printInformation()
            {
                Console.WriteLine("Name: " + NameOfMagazine);
                Console.WriteLine("Year: " + YearOfPublishing);
                Console.WriteLine("Description: " + MagazineDescription);
                Console.WriteLine("Phone Number: " + PhoneNumber);
                Console.WriteLine("Email: " + EmailOfMagazine);
            }

            public void inputInformation()
            {
                Console.WriteLine("Enter a name: ");
                NameOfMagazine = Console.ReadLine();
                Console.WriteLine("Enter a year of publishing: ");
                while (!int.TryParse(Console.ReadLine(), out _yearOfPublishing))
                {
                    Console.WriteLine("Invalid,Enter a correct year of publishing: ");
                }
                Console.WriteLine("Enter a magazine description: ");
                MagazineDescription = Console.ReadLine();
                Console.WriteLine("Enter a phone number: ");
                PhoneNumber = Console.ReadLine();
                Console.WriteLine("Enter a email: ");
                EmailOfMagazine = Console.ReadLine();
            }
        }
    }