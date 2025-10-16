using System;
using System.Collections.Generic;
using System.Diagnostics;

public class Roomfileoperations
{
	private const string _filename = "RoomFile.txt";
    private static string _mark = "#//#";

    private static bool _savetofile(Room room)
	{
		bool saved = false;
		using (var file = new StreamWriter(_filename, true))
		{
			file.WriteLine(room.Id + _mark + room.GetTypeRomeString() + _mark + room.GetStatusString() + _mark + room.Price + _mark + room.Capacity + _mark + room.Description+ _mark + room.Amenities);
			saved = true;
			
		}
		return saved;
	}
	private static List<Room> _readdatafromfile(string Mark = "#//#")
	{
		List<Room> rooms=new List<Room>();
        if (!File.Exists(_filename))
            return rooms;
		using (var file = new StreamReader(_filename)) {

			string Line;
			while((Line = file.ReadLine()) != null)
			{
                var parts = Line.Split(new string[] { Mark }, StringSplitOptions.None);
                if (parts.Length >= 7)
                {
                    Room room = new Room();
                    room.Id = int.Parse(parts[0]);
                    room.SetRoomType((ERoomType)Enum.Parse(typeof(ERoomType), parts[1]));
                    room.SetStatus((ERoomStatus)Enum.Parse(typeof(ERoomStatus), parts[2]));
                    room.Price = double.Parse(parts[3]);
                    room.Capacity = int.Parse(parts[4]);
                    room.Description = parts[5];
                    room.Amenities = parts[6];

                    rooms.Add(room);
                }
            }
		}
		return rooms;
    }
    public static bool UpdateRoomStatus(int roomId, ERoomStatus newStatus)
    {
        var rooms = ReadDataFromFile();
        var room = rooms.FirstOrDefault(r => r.Id == roomId);

        if (room == null)
            return false;

        room.SetStatus(newStatus);

        using (var file = new StreamWriter(_filename, false))
        {
            foreach (var r in rooms)
            {
                file.WriteLine(
                    r.Id + _mark +
                    r.GetTypeRomeString() + _mark +
                    r.GetStatusString() + _mark +
                    r.Price + _mark +
                    r.Capacity + _mark +
                    r.Description + _mark +
                    r.Amenities
                );
            }
        }

        return true;
    }
    public static bool SaveDataToFile(Room room)
	{
		return _savetofile(room);
	}
	public static List<Room>ReadDataFromFile()
	{
		return _readdatafromfile();
	}
}
