using System;

namespace SimpleClassLibrary
{
    public class Airplane
    {
        protected string DepartureCity;
        protected string ArrivalCity;
        protected Date DepartureDate;
        protected Date ArrivalDate;

        protected double DistanceKm;

        public string DepartureCityProp { get => DepartureCity; set => DepartureCity = value; }
        public string ArrivalCityProp { get => ArrivalCity; set => ArrivalCity = value; }
        public Date DepartureDateProp { get => DepartureDate; set => DepartureDate = value; }
        public Date ArrivalDateProp { get => ArrivalDate; set => ArrivalDate = value; }

        public double DistanceKmProp { get => DistanceKm; set => DistanceKm = value; }

        public double DistanceMeters => DistanceKm * 1000;
        public double DistanceMiles => DistanceKm * 0.621371;

        public Airplane()
        {
            DepartureCity = "Unknown";
            ArrivalCity = "Unknown";
            DepartureDate = new Date();
            ArrivalDate = new Date();
        }

        public Airplane(string dep, string arr, Date depDate, Date arrDate, double distanceKm)
        {
            DepartureCity = dep;
            ArrivalCity = arr;
            DepartureDate = new Date(depDate);
            ArrivalDate = new Date(arrDate);
            DistanceKm = distanceKm;
        }

        public Airplane(string dep, string arr)
        {
            DepartureCity = dep;
            ArrivalCity = arr;
            DepartureDate = new Date();
            ArrivalDate = new Date();
            DistanceKm = 0;
        }

        public Airplane(Airplane other)
        {
            DepartureCity = other.DepartureCity;
            ArrivalCity = other.ArrivalCity;
            DepartureDate = new Date(other.DepartureDate);
            ArrivalDate = new Date(other.ArrivalDate);
            DistanceKm = other.DistanceKm;
        }

        public int GetTotalTime()
        {
            TimeSpan diff = ArrivalDate.ToDateTime() - DepartureDate.ToDateTime();
            return (int)diff.TotalMinutes;
        }

        public bool IsArrivingToday()
        {
            return DepartureDate.DayProp == ArrivalDate.DayProp
                && DepartureDate.MonthProp == ArrivalDate.MonthProp
                && DepartureDate.YearProp == ArrivalDate.YearProp;
        }

        public void SetDistance(double value, DistanceUnits unit)
        {
            switch (unit)
            {
                case DistanceUnits.Kilometers:
                    DistanceKm = value;
                    break;

                case DistanceUnits.Meters:
                    DistanceKm = value / 1000;
                    break;

                case DistanceUnits.Miles:
                    DistanceKm = value / 0.621371;
                    break;
            }
        }

        public string DistanceInfo()
        {
            return $"Дальність: {DistanceKm:F2} км | {DistanceMeters:F2} м | {DistanceMiles:F2} миль";
        }

        public override string ToString()
        {
            return $"Рейс: {DepartureCity} → {ArrivalCity}\n" +
                   $"Відправлення: {DepartureDate}\n" +
                   $"Прибуття: {ArrivalDate}\n" +
                   $"Час у дорозі: {GetTotalTime()} хв\n" +
                   $"Прибуття в той самий день: {IsArrivingToday()}\n" +
                   $"{DistanceInfo()}";
        }
    }
}
