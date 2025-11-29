public static class Task6
{
    public static void Run()
    {
        Shop myShop =  new Shop("DotaShop",
            "Pydg 21","Different types of skins","+380667635479","sashadako@gmail.com");
        myShop.printInformation();
        Shop anotherShop = new Shop();
        anotherShop.inputInformation();
        anotherShop.printInformation();
    }

    public class Shop
    {
        private string _phoneNumberOfShop;
        private string _emailOfShop;
        public string NameOfShop{get;set;}
        public string AddressOfShop{get;set;}
        public string DescriptionOfProfileShop{get;set;}
        public string PhoneNumberOfShop{
            get => _phoneNumberOfShop;

            set
            {
                if(value.StartsWith('+') && value.Length >= 10 && !string.IsNullOrWhiteSpace(value)) _phoneNumberOfShop = value;
                else Console.WriteLine("Phone number is invalid");
            }
            
        }
        public string EmailOfShop{
            get => _emailOfShop;
            set
            {
                if(value.Contains('@') && !string.IsNullOrWhiteSpace(value))  _emailOfShop = value;
                else Console.WriteLine("Invalid email address");
            }
            
        }
        
        
        public Shop(){}

        public Shop(string name, string address, string description, string phoneNumber, string email)
        {
            NameOfShop = name;
            AddressOfShop = address;
            DescriptionOfProfileShop = description;
            PhoneNumberOfShop = phoneNumber;
            EmailOfShop = email;
            
        }

        public void printInformation()
        {
            Console.WriteLine("Name: " + NameOfShop);
            Console.WriteLine("Address: " + AddressOfShop);
            Console.WriteLine("Description: " + DescriptionOfProfileShop);
            Console.WriteLine("Phone Number: " + PhoneNumberOfShop);
            Console.WriteLine("Email: " + EmailOfShop);
        }

        
        public void inputInformation()
                {
                    do
                    {
                        Console.WriteLine("Enter a name  for a shop: ");
                        NameOfShop = Console.ReadLine();
                    } while (NameOfShop == null);
                    do
                    {
                        Console.WriteLine("Enter an address for a shop: ");
                        AddressOfShop = Console.ReadLine();
                    } while (AddressOfShop == null);
                    do
                    {
                        Console.WriteLine("Enter a description for a shop: ");
                        DescriptionOfProfileShop = Console.ReadLine();
                    } while (DescriptionOfProfileShop == null);

                    string inputForNumber;
                    do
                    {
                        Console.WriteLine("Enter a phone number for a shop: ");
                        inputForNumber = Console.ReadLine();
                        PhoneNumberOfShop = inputForNumber;
                    } while (PhoneNumberOfShop != inputForNumber);

                    string inputForEmail;
                    do
                    {
                        Console.WriteLine("Enter an email for a shop: ");
                        inputForEmail = Console.ReadLine();
                        EmailOfShop = inputForEmail;
                    } while (EmailOfShop != inputForEmail);
                }
        
        
    }
}