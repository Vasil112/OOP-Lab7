using System;

namespace SimpleClassLibrary
{
    public class Date
    {
        protected int Year;
        protected int Month;
        protected int Day;
        protected int Hours;
        protected int Minutes;

        public int YearProp { get => Year; set => Year = value; }
        public int MonthProp { get => Month; set => Month = value; }
        public int DayProp { get => Day; set => Day = value; }
        public int HoursProp { get => Hours; set => Hours = value; }
        public int MinutesProp { get => Minutes; set => Minutes = value; }

        public Date() { Year = 2000; Month = 1; Day = 1; Hours = 0; Minutes = 0; }

        public Date(int year, int month, int day, int hours, int minutes)
        {
            Year = year; Month = month; Day = day; Hours = hours; Minutes = minutes;
        }

        public Date(int year, int month, int day)
            : this(year, month, day, 0, 0) { }

        public Date(Date other)
        {
            Year = other.Year; Month = other.Month; Day = other.Day;
            Hours = other.Hours; Minutes = other.Minutes;
        }

        public override string ToString()
        {
            return $"{Day:D2}.{Month:D2}.{Year} {Hours:D2}:{Minutes:D2}";
        }

        public DateTime ToDateTime()
        {
            return new DateTime(Year, Month, Day, Hours, Minutes, 0);
        }
    }
}
