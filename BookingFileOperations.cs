using System;

public class BookingFileOperations
{
	private const string _filename = "BookingFile.txt";
	private const string _mark = "#//#";


    private static bool _savebookingtofile(Booking booking )
	{
		bool save = false;

		using (var file = new StreamWriter(_filename, true))
		{
			file.WriteLine(
				booking.IdBooking + _mark +
				booking.CustomerId + _mark +
				booking.CustomerName+_mark+
				booking.RoomId + _mark +
                booking.RoomType+_mark+
				booking.CheckIn.ToString() + _mark +
				booking.CheckOut.ToString() + _mark +
				booking.NumberOfNights+_mark+booking.TotalPrice
			);
			save = true;
		}
		return save;
	}
    private static List<Booking> _readdatabookingFromFile()
    {
        var list = new List<Booking>();
        if (!File.Exists(_filename))
            return list;

        using (var file = new StreamReader(_filename))
        {
            string line;
            while ((line = file.ReadLine()) != null)
            {
                var parts = line.Split(new string[] { _mark }, StringSplitOptions.None);
                if (parts.Length >= 9)
                {
                    Booking booking = new Booking();
                    booking.IdBooking = int.Parse(parts[0]);
                    booking.CustomerId = int.Parse(parts[1]);
                    booking.CustomerName = parts[2];
                    booking.RoomId = int.Parse(parts[3]);
                    booking.RoomType = (ERoomType)Enum.Parse(typeof(ERoomType), parts[4]);
                    booking.CheckIn = Data.Parse(parts[5]); 
                    booking.CheckOut = Data.Parse(parts[6]);
                    booking.NumberOfNights = int.Parse(parts[7]);
                    booking.TotalPrice=double.Parse(parts[8]);
                    list.Add(booking);
                }
            }
        }
        return list;
    }

    public static bool SaveBookingToFile(Booking booking)
    {
        return _savebookingtofile(booking);
    }

    public static List<Booking>ReadDataBookingFromFile()
    {
        return _readdatabookingFromFile();
    }
}
