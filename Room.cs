using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
public enum ERoomType { Single = 1, Double = 2, Suite = 3 }
public enum ERoomStatus { Available = 1, Occupied = 2, Maintenance = 3 };
public class Room
{
	
   private int _id;
    private double _price;
	private int _capacity;

    public ERoomType _roomtype;
	private ERoomStatus _status;
	private string _description;
    private string _amenities;
	public Room()
	{
       

    }
    public Room(int Id, ERoomType Roomtype,double Price,string Description,int Capacity)
	{

		this.Id = Id;
		_roomtype = Roomtype;
		this.Price = Price;
		this._status = ERoomStatus.Available;
	     this.Description= Description;
		this.Capacity = Capacity;
	}

	public int Id {
		get { return _id; }
		set { if (value > 0) _id = value;
			else
			{
                throw new Exception("ID must be positive");
            }; }
	}
	public int Capacity
    {
		get { return _capacity; }
		set { if (value > 0) _capacity = value;
			else
			{
                throw new Exception("Capacity must be positive");
            }; }
	}
	public double Price
	{
		get { return _price; }
		set
		{
		
				if(value > 0)
				{
					_price = value;
				}
				else
                    throw new Exception("Price must be positive");

            
			
			
		}
		
		
	}
	public ERoomType GetRomeType() => _roomtype;
	public ERoomStatus GetStatus() => _status;
	public string Description { get { return _description; } set { _description = value; } }
	public string GetTypeRomeString() => _roomtype.ToString();
	public string GetStatusString() => _status.ToString();
	public string Amenities { get => _amenities;set { _amenities = value; } }
    public void SetRoomType(ERoomType roomType)
    {
        _roomtype = roomType;
        InitializeAmenities();
    }
	public void SetStatus(ERoomStatus status)
	{
		_status = status;
	}

    double CalculateCost(int numberOfNights)
	{
		if(numberOfNights<0)
		{
			numberOfNights = 0;
		}
		return Price*numberOfNights;
	}

	private void InitializeAmenities()
	{
		switch (_roomtype)
		{
			case ERoomType.Single:
				_amenities = "Single , Bed , WiFi , TV" ;
				break;
			case ERoomType.Double:
				_amenities = "Single ,Two Bed , WiFi , TV , Mini , Fridge";

                break;
			case ERoomType.Suite:
				_amenities = "Single ,Four Bed , WiFi , Smart , TV , Refrigerator , AC" ;
				break;
		}

	}
    public static void DisplayRoomDetails(Room room)
    {
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Cyan;
        TypeLine($"🏠 Room Information   |", 1);
        Console.WriteLine(new string('─', 66));

        Console.ForegroundColor = ConsoleColor.White;
        TypeLine($"🆔 Room ID         : {room.Id}");
        TypeLine($"🛏️ Room Type       : {room.GetRomeType()}");
        TypeLine($"📶 Status          : {room.GetStatusString()}");
        TypeLine($"💰 Price/Night     : {room.Price:N0} EGP");
        TypeLine($"👥 Capacity        : {room.Capacity} Guests");
        TypeLine($"📝 Description     : {room.Description}");
        TypeLine($"✨ Amenities       : {room.Amenities}");

        Console.WriteLine(new string('─', 70));

        Console.ForegroundColor = ConsoleColor.Yellow;
		if (room.GetStatus() == ERoomStatus.Available)
		{ 
			TypeLine("✅ This room is available for booking!"); 
		}
		else
			TypeLine("❌ This room is currently occupied.");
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
    public bool IsAvailable()
	{
		return _status == ERoomStatus.Available;
	}
	private static bool InputNewRoom()
	{
		Room room = new Room();
		short chooise;
		Console.Write("Enter Id Room : ");
		room.Id = int.Parse(Console.ReadLine());
		Console.WriteLine("Chooise The Room Type : ");
		Console.WriteLine("[1]Single..");
		Console.WriteLine("[2]Double..");
		Console.WriteLine("[3]Suite..");
		Console.Write("Enter Number ? ");
		chooise = short.Parse(Console.ReadLine());

		room.SetRoomType((ERoomType)chooise);
		Console.Write("Enter Price One Night ? ");
		room.Price = Double.Parse(Console.ReadLine());

		Console.Write("Enter The Capacity ? ");
		room.Capacity =int.Parse( Console.ReadLine());

		Console.WriteLine("Chooise The Room Status");
		Console.WriteLine("[1]Available..");
		Console.WriteLine("[2]Occupied..");
		Console.WriteLine("[3]Maintenance..");
		Console.Write("Enter Number ? ");
		chooise = short.Parse(Console.ReadLine());
		room.SetStatus((ERoomStatus)chooise);
		Console.Write("Enter The Description of Room ? ");
		room.Description = Console.ReadLine();

		return (Roomfileoperations.SaveDataToFile(room));
		
    }
	public static void SaveNewRoom()
	{
		if(InputNewRoom())
		{
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Room saved successfully!");
            Console.ResetColor();

        }
        else
		{
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Room Not saved!");
            Console.ResetColor();

        }
    }

    public static void PrintAllRoom()
    {
        List<Room> list = Roomfileoperations.ReadDataFromFile();
        foreach (var room in list)
        {
            DisplayRoomDetails(room);
            Console.WriteLine("==============================\n");

        }
    }

	private static bool _updateroomstatus()
	{
        bool right = false;
        int IdRoom;
        do
        {
            List<Room> rooms = Roomfileoperations.ReadDataFromFile();
            Console.Write("Enter ID Room ? ");
            IdRoom = int.Parse(Console.ReadLine());
            foreach (Room room in rooms)
            {
                if (room.Id == IdRoom)
                {
                    right = true;
					short choice;
                    Console.WriteLine("Chooise The Room Status");
                    Console.WriteLine("[1]Available..");
                    Console.WriteLine("[2]Occupied..");
                    Console.WriteLine("[3]Maintenance..");
                    Console.Write("Enter Number ? ");
                    choice = short.Parse(Console.ReadLine());
                    bool updated = Roomfileoperations.UpdateRoomStatus(room.Id, (ERoomStatus)choice);

                    return true;
                }

            }
            if (!right)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Id Is Not Right !.\n Enter IdRoom Again..");
                Console.ResetColor();
            }

        } while (true == false);
		return false;
    }
	public static void UpdateRoomStatus()
	{
		if (_updateroomstatus())
		{
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("The Update Room Status Done successful.");
			Console.ResetColor();
		}
		else
		{
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("The Update Room Status Not Done successful.");
            Console.ResetColor();
        }
	}
}
