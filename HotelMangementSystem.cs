using System;
using System.Data;

public class HotelMangementSystem
{
	enum EChoices {EAddCustmor=1, EViewAllCustomers=2, EAddRoom=3, EViewAllRoom=4,EAddBooking=5, EViewAllBooking=6,EAddBill=7,ESearchBookin=8, EUpdateRoomStatus=9, Exit=10}
	private static void AddCustmor()
	{
		Customer.AddNewCustmor();
	}
	private static void ViewAllCustomers() {

		Customer.PrintAllCustomer();
	}
	private static void AddNewRoom()
	{
		Room.SaveNewRoom();
	}
	private static void ViewAllRoom()
	{
		Room.PrintAllRoom();
	}
	private static void AddNewBooking()
	{
		Booking.AddNewBooking();
	}
	private static void ViewAllBooking()
	{
		Booking.PrintAllBooking();
	}
	private static void GenerateBill()
	{
		int idbooking;
		Bill bill = new Bill();
		Console.WriteLine("Enter Id Booking ? ");
		idbooking=int .Parse(Console.ReadLine());
		bill.Display(idbooking);
	}

    private static void SearchBooking()
	{
        Booking.SearchBooking();
	}
    private static void UpdateRoomStatus()
    {
        Room.UpdateRoomStatus();
    }

    static void ReturnToMainMenu()
    {
      Console.ForegroundColor= ConsoleColor.Green;
        Console.WriteLine("Press Enter to return to the Main Menu...");
        Console.ReadLine();
        CreatMainMenu();
    }
    private static void CreatMainMenu()
    {
        short Choice;
        EChoices eChoices;
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        //Console.WriteLine("===========================================");
        //Console.WriteLine("        HOTEL MANAGEMENT SYSTEM      ");
        //Console.WriteLine("===========================================");
        CreatTitle.Title("HOTEL MANAGEMENT SYSTEM");
        Console.ResetColor();
        Console.WriteLine("[1] Add New Customer");
        Console.WriteLine("[2] View All Customers");
        Console.WriteLine("[3] Add New Room");
        Console.WriteLine("[4] View All Rooms");
        Console.WriteLine("[5] Make a New Booking");
        Console.WriteLine("[6] View All Bookings");
        Console.WriteLine("[7] Generate Bill");
        Console.WriteLine("[8] Search Booking");
        Console.WriteLine("[9] Update Room Status");
        Console.WriteLine("[10] Exit");
        Console.WriteLine("===========================================");
        Console.Write("Enter your choice (1-10): ");
		Choice=short.Parse(Console.ReadLine());
        EChoices eChoice = (EChoices)Choice; 

        Console.Clear();

        switch (eChoice)
        {
            case EChoices.EAddCustmor:
                Console.Clear();
                CreatTitle.Title("Add New Customer Screen");
                AddCustmor();
                ReturnToMainMenu();
                    break;

            case EChoices.EViewAllCustomers:
                Console.Clear();
                CreatTitle.Title("View All Customer Screen");
                ViewAllCustomers();
                ReturnToMainMenu();
                break;

            case EChoices.EAddRoom:
                Console.Clear();
                CreatTitle.Title("Add Room Screen");

                AddNewRoom();
                ReturnToMainMenu();
                break;

            case EChoices.EViewAllRoom:
                Console.Clear();
                CreatTitle.Title("View All Room Screen");

                ViewAllRoom();
                ReturnToMainMenu();
                break;

            case EChoices.EAddBooking:
                Console.Clear();
                CreatTitle.Title("Add Booking Screen");

                AddNewBooking();
                ReturnToMainMenu();
                break;

            case EChoices.EViewAllBooking:
                Console.Clear();
                CreatTitle.Title("View All Booking Screen");

                ViewAllBooking();
                ReturnToMainMenu();
                break;

            case EChoices.EAddBill:
                Console.Clear();
                CreatTitle.Title("Bill Screen");
                GenerateBill();
                ReturnToMainMenu();
                break;

            case EChoices.ESearchBookin:
                Console.Clear();
                CreatTitle.Title("Search Booking Screen");
                SearchBooking();
                ReturnToMainMenu();
                break;

            case EChoices.EUpdateRoomStatus:
                Console.Clear();
                CreatTitle.Title("Update Room Status Screen");
                UpdateRoomStatus();
                ReturnToMainMenu();
                break;

            case EChoices.Exit:
                Console.Clear();
                CreatTitle.Title("Exit Screen");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(" Exiting the system... Goodbye!");
                Console.ResetColor();
                break;

            default:
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("⚠ Invalid choice! Please select a number between 1 and 10.");
                Console.ResetColor();
                break;
        }

        if (Choice != 10)
        {
            Console.WriteLine("\nPress any key to return to the main menu...");
            Console.ReadKey();
        }

    }
    public static void MainMenu()
    {
        CreatMainMenu();
    }
}
