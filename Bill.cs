using System;

public class Bill
{
	private const double TAX_RATE = 0.12;

    private static int _counter = 1;
	private readonly int _idBill = _counter;
	
   
    public  double RoomCharges { get; set; }

    public Bill()
	{
		_counter++;
	}
    private double GetTotalAmount()
	{
        double totalBeforeTax = RoomCharges ;
        double taxAmount = totalBeforeTax * TAX_RATE;
        return totalBeforeTax + taxAmount;
    }
    private static void TypeLine(string text, int delay = 2)
    {
        foreach (char c in text)
        {
            Console.Write(c);
            Thread.Sleep(delay); 
        }
        Console.WriteLine();
    }
    public  void Display(int idBooking)
    {
        List<Booking> bookings = BookingFileOperations.ReadDataBookingFromFile();
        var book = bookings.FirstOrDefault(b => b.IdBooking == idBooking);

        if (book == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n❌ Booking ID not found!");
            Console.ResetColor();
            return;
        }

        RoomCharges = book.TotalPrice;
        double tax = RoomCharges * TAX_RATE;
        double totalAmount = RoomCharges + tax;

        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Cyan;
        TypeLine($"💵 Billing Details   | ", 1);
        Console.WriteLine(new string('─', 70));

        Console.ForegroundColor = ConsoleColor.White;
        TypeLine($"🧾 Bill ID         : {_idBill}");
        TypeLine($"📦 Booking ID      : {book.IdBooking}");
        TypeLine($"👤 Customer Name   : {book.CustomerName}");
        TypeLine($"🏠 Room Type       : {book.RoomType}");
        TypeLine($"🌙 Nights          : {book.NumberOfNights}");
        TypeLine($"💰 Room Charges    : {RoomCharges:N0} EGP");
        TypeLine($"🧾 Tax (12%)       : {tax:N0} EGP");
        TypeLine($"💵 Total Amount    : {totalAmount:N0} EGP");
        Console.WriteLine(new string('─', 70));

        Console.ForegroundColor = ConsoleColor.Yellow;
        TypeLine($"📅 Check-In Date   : {book.CheckIn:dd/MM/yyyy}");
        TypeLine($"📅 Check-Out Date  : {book.CheckOut:dd/MM/yyyy}");

        Console.WriteLine(new string('═', 70));
        Console.ForegroundColor = ConsoleColor.Green;
        TypeLine("✅ Payment processed successfully!");
        TypeLine("✨ Thank you for staying with us ✨");
        Console.WriteLine(new string('═', 70));

        Console.ResetColor();
    }

    
}
