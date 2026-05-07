using Fawry_Quantam_Radar.Enums;

namespace Fawry_Quantam_Radar.Models
{
    public class Observation
    {
        public Observation(string plateNumber, CarType type, DateTime date, decimal speed, bool isSeatBeltFastened)
        {
            PlateNumber = plateNumber;
            Type = type;
            Date = date;
            Speed = speed;
            IsSeatBeltFastened = isSeatBeltFastened;
        }

        public string PlateNumber { get; }
        public CarType Type { get; }
        public DateTime Date { get; }
        public decimal Speed { get; }
        public bool IsSeatBeltFastened { get; }


    }

}
