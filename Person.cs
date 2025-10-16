using System;
using System.Diagnostics.Metrics;

abstract class Person
{
    
	public  int Id { get; set; }
  public	string Name { get; set; }
	public string Phone {  get; set; }
	public string Email {  get; set; }
    protected Person()
    {
        
    }

    protected Person(string name,string phone,string email)
    {
        this.Name=name;
        this.Phone=phone;
        this.Email=email;

    }
    public virtual void Display()
	{
		Console.WriteLine($"ID: {this.Id}");
        Console.WriteLine($"Name: {this.Name}");
        Console.WriteLine($"Phone: {this.Phone}");
        Console.WriteLine($"Email: {this.Email}");

    }
}
