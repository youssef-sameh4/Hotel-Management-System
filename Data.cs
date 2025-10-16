using System;
using static System.Net.Mime.MediaTypeNames;

public class Data
{
	private int _day;
	private int _month;
	private int _year;

    public Data()
    {
        DateTime now = DateTime.Now;
       this.Year = now.Year;
        this.Month = now.Month;
        this.Day = now.Day;
    }
    public Data(int Day, int Month, int Year)
    {
        this.Year = Year;
        this.Month = Month;
        this.Day = Day;
    }
    public Data(string dateStr)
    {
        string[] formats = { "d/M/yyyy", "dd/MM/yyyy" };

        if (DateTime.TryParseExact(dateStr, formats, null,
            System.Globalization.DateTimeStyles.None, out DateTime date))
        {
            Year = date.Year;
            Month = date.Month;
            Day = date.Day;
        }
        else
        {
            Console.WriteLine("❌ Invalid date format! Please enter as dd/mm/yyyy.");
            Day = 1;
            Month = 1;
            Year = 2000;
        }
    }
    public int Day { get => _day;
        set
        {
            {
                 int daysInMonth = DateTime.DaysInMonth(Year, Month);
            if (value > 0 && value <= daysInMonth)
            {
                _day = value;
            }
            else
            {
                throw new ArgumentException("Invalid day value"); 
            
            }
        }
		}

	}
    public int Month
    {
        get => _month; set
        {

            if (value > 0 && value <= 12)
            {
                _month = value;
            }
            else
            {
                throw new ArgumentException("Invalid Month value");
            }
            
        }

    }
    public int Year
    {
        get => _year;
        set
        {
            
                if (value > 0)
                {
                    _year = value;
                }
              else
               {
                   throw new ArgumentException("Invalid day value");
              
               }
        }

    }

    public static Data Parse(string dateStr)
    {
        var parts = dateStr.Split('/');
        return new Data
        {
            Day = int.Parse(parts[0]),
            Month = int.Parse(parts[1]),
            Year = int.Parse(parts[2])
        };
    }
    public static bool operator <(Data datain,Data dataout)
    {
        if (datain.Year != dataout.Year) return datain.Year < dataout.Year;
        if(datain.Month != dataout.Month)return datain.Month < dataout.Month;
        return datain.Day < dataout.Day;
    }
    public static bool operator >(Data datain, Data dataout)
    {
        if (datain.Year != dataout.Year) return datain.Year > dataout.Year;
        if (datain.Month != dataout.Month) return datain.Month > dataout.Month;
        return datain.Day > dataout.Day;
    }
    public static int operator -(Data datain, Data dataout)
    {
        DateTime d1 = new DateTime(datain.Year, datain.Month, datain.Day);
        DateTime d2 = new DateTime(dataout.Year, dataout.Month, dataout.Day);
        return Math.Abs((d2 - d1).Days);
    }
    public override string ToString()
    {
        return $"{this.Day}/{this.Month}/{this._year}";
    }
}
