using System;

 class Customer:Person
{
    
  public string Address {  get; set; }
   public string IdProof { get; set; }
    
    private int _numberofmembers;
   public int NumberOfMembers { get=>this._numberofmembers;
        set
        {
            if (value > 0) this._numberofmembers = value;
            else
            {
                throw new Exception("Nubmer Of Members must be positive Number");
            };
        } 
    
    }
    public Customer()
    {
        
    }
    public Customer(string name,string phone,string email,string address,string idproof, int numbermember) :base(name,phone,email)
    {
        
        Address = address;
        IdProof = idproof;
       
        this.NumberOfMembers = numbermember;

    }
    public static void DisplayCustomerDetails(Customer customer)
    {
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Cyan;
        TypeLine($"🧾 Customer Info   | ", 1);
        Console.WriteLine(new string('─', 66));

        Console.ForegroundColor = ConsoleColor.White;
        TypeLine($"🪪 Customer ID     : {customer.Id}");
        TypeLine($"👤 Name            : {customer.Name}");
        TypeLine($"📞 Phone           : {customer.Phone}");
        TypeLine($"📧 Email           : {customer.Email}");
        TypeLine($"🏙️ Address         : {customer.Address}");

        Console.WriteLine(new string('─', 66));
        Console.ForegroundColor = ConsoleColor.Green;
        TypeLine("✅ Customer data loaded successfully!");
        Console.WriteLine(new string('═', 66));
        Console.ResetColor();
    }

    private static void TypeLine(string text, int delay = 5)
    {
        foreach (char c in text)
        {
            Console.Write(c);
            Thread.Sleep(delay);
        }
        Console.WriteLine();
    }
    private static bool InPutData()
    {
        Customer customer = new Customer();
        Console.Write("Enter ID : ");
        customer.Id = int.Parse(Console.ReadLine());
        Console.Write("Enter Your Name : ");
        customer.Name = Console.ReadLine();
        Console.Write("Enter Your Phone : ");
        customer.Phone =Console.ReadLine();
        Console.Write("Enter Your Email : ");
        customer.Email = Console.ReadLine();
        Console.Write("Enter Your Address : ");
        customer.Address = Console.ReadLine();
        Console.Write("Enter Your IdProof : ");
        customer.IdProof = Console.ReadLine();
        Console.Write("Enter Number OF Members : ");
        customer.NumberOfMembers = int .Parse(Console.ReadLine());
       if( FileCustomer.SaveDataTofile(customer))
        {
            return true;
        }
       else
        {
            return false;
        }

    }
    public static void AddNewCustmor()
    {
         if(InPutData())
        {
            Console.WriteLine("Saved Done..");
        }
         else
        {
            Console.WriteLine("Data Custmor Not Saved ..");
        }
    }
    public static void PrintAllCustomer()
    {
        List<Customer> list = FileCustomer.ReadDataFromFile();
        foreach (var customer in list)
        {
            DisplayCustomerDetails(customer);
            Console.WriteLine("==============================\n");

        }
    }
}
