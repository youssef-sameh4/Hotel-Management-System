using System;
using System.ComponentModel;
using System.Threading;
public class Booking 
{
    private static int Counter = 1;
    private int _idBooking;
    public int IdBooking { get => ++Counter; set => _idBooking = value; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; }
    public int RoomId { get; set; }
    public ERoomType RoomType { get; set; }
    public Data CheckIn { get; set; } = new Data();
    public Data CheckOut { get; set; } = new Data();
    public double TotalPrice;

    public int NumberOfNights { get; set; }

    public Booking()
	{
         
	}
    public Booking(int custmorid,string CustomerName,short RoomType,string Chick_in,string Chick_out)
    {
      
        this.CustomerId = custmorid;
        this.CustomerName = CustomerName;
        this.RoomType =(ERoomType) RoomType;
        this.CheckIn = new Data(Chick_in);
        this.CheckOut = new Data(Chick_out);


    }
    private void CalculateTotalPrice(Room room)
    {
        TotalPrice=NumberOfNights* room.Price;
    }

    public int CalculateNumberOfNights(Data datain , Data dataout)
    {
        NumberOfNights = dataout - datain;
        return NumberOfNights;
    }
 

    public static void DisplayBookingDetails(Booking booking)
    {
        Console.ResetColor();
    
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(new string('─', 66));
        Console.ForegroundColor = ConsoleColor.White;
        TypeLine($"🧾 Booking ID     : {booking.IdBooking}");
        TypeLine($"👤 Customer ID    : {booking.CustomerId}");
        TypeLine($"🪪 Customer Name  : {booking.CustomerName}");
        TypeLine($"🏠 Room ID        : {booking.RoomId}");
        TypeLine($"🛏️ Room Type      : {booking.RoomType}");
        TypeLine($"📆 Check-In Date  : {booking.CheckIn:dd/MM/yyyy}");
        TypeLine($"📆 Check-Out Date : {booking.CheckOut:dd/MM/yyyy}");
        TypeLine($"🌙 Nights         : {booking.NumberOfNights}");
        TypeLine($"💵 Total Price    : {booking.TotalPrice:N0} EGP");
        Console.WriteLine(new string('─', 66));

        Console.ForegroundColor = ConsoleColor.Green;
        TypeLine("✅ Thank you for choosing our hotel!");
        TypeLine("✨ We hope you enjoy your stay ✨");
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
    private static bool _addnewbooking()
    {
        Console.Write("Enter Room ID: ");
        int roomId = int.Parse(Console.ReadLine());
        Console.Write("Enter Customer ID: ");
        int customerId = int.Parse(Console.ReadLine());

        var customers = FileCustomer.ReadDataFromFile();
        var customer = customers.FirstOrDefault(c => c.Id == customerId);
        if (customer == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("Customer not found!");
            return false;
        }

        var rooms = Roomfileoperations.ReadDataFromFile();
        var room = rooms.FirstOrDefault(r => r.Id == roomId);

        if (room == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("Room not found!");
            return false;
        }
        if(room.GetStatus()!=ERoomStatus.Available)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("This room is not available right now!");
            return false;
        }
        Console.Write("Enter Check-In Date (dd/mm/yyyy): ");
        var checkIn = new Data(Console.ReadLine());
        Console.Write("Enter Check-Out Date (dd/mm/yyyy): ");
        var checkOut = new Data(Console.ReadLine());
        Roomfileoperations.UpdateRoomStatus(room.Id, ERoomStatus.Occupied);

        Booking booking = new Booking
        {
            CustomerId = customerId,
            CustomerName = customer.Name,
            RoomId = roomId,
            RoomType = room.GetRomeType(),
            CheckIn = checkIn,
            CheckOut = checkOut
            
        };

        booking.NumberOfNights = booking.CalculateNumberOfNights(checkIn, checkOut);
        booking.CalculateTotalPrice(room);

        BookingFileOperations.SaveBookingToFile(booking);

        return true;
    }
    private static void _searchbooking()
    {
        bool right=false;
        int Idbooking;
        do
        {
            List<Booking> bookings = BookingFileOperations.ReadDataBookingFromFile();
            Console.Write("Enter ID Booking ? ");
            Idbooking=int.Parse(Console.ReadLine());
            foreach (Booking booking in bookings) { 
               if(booking.IdBooking== Idbooking)
                {
                    right= true;
                    DisplayBookingDetails(booking);
                    break;
                }
            
            }
            if (!right)
            {
                Console.ForegroundColor= ConsoleColor.Red;
                Console.WriteLine("Id Is Not Right !.\n Enter IDBooking Again..");
                Console.ResetColor();
            }

        }while (true==false);
    }
    public static void SearchBooking()
    {
        _searchbooking();
    }
    public static void AddNewBooking()
    {
        if(_addnewbooking())
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Booking saved successfully!");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Booking Not saved !");
            Console.ResetColor();
        }
    }
    public static void PrintAllBooking()
    {
       List<Booking>list= BookingFileOperations.ReadDataBookingFromFile();
        foreach (var booking in list) {
            DisplayBookingDetails(booking);
            Console.WriteLine("==============================\n");

        }
    }
    
}
