using System;

 class FileCustomer
{
	private const string _filename = "Customers_File.txt";

    private static bool _saveToFile(Customer customer,string Mark= "#//#")
	{
		bool saved = false;
		using(var file=new StreamWriter(_filename, true))
		{
			file.WriteLine(  customer.Id+Mark+ customer.Name + Mark+customer.Phone + Mark  + customer.Email + Mark + customer.IdProof + Mark + customer.Address+Mark+customer.NumberOfMembers);
			saved = true;
		}
		return saved;
	}
	private static List<Customer>_readdatafromfile(string Mark = "#//#")
	{
		var list = new List<Customer>();
        if (!File.Exists(_filename))
            return list;

        using (var file=new StreamReader(_filename))
		{
			string line;
			while((line=file.ReadLine())!=null)
			{
                var parts = line.Split(new string[] { Mark }, StringSplitOptions.None);
				if(parts.Length>=7)
				{
					Customer customer = new Customer();

					customer.Id = int.Parse(parts[0]);
                    customer.Name = parts[1];
                    customer.Phone = parts[2];
					customer.Email = parts[3];
                    customer.IdProof = parts[4];
                    customer.Address = parts[5];
					customer.NumberOfMembers=int.Parse(parts[6]);

                    list.Add(customer);

                }

                
			}
		}
		return list;
	}
	public static bool SaveDataTofile(Customer customer)
	{
		return _saveToFile(customer);

    }
	public static List<Customer>ReadDataFromFile()
	{
		return _readdatafromfile();
	}
}
