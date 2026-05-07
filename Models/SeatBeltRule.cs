using Fawry_Quantam_Radar.Abstractions;

namespace Fawry_Quantam_Radar.Models
{
    public class SeatBeltRule : IRule
    {
        public decimal Fees { get; } = 100m;

        public string RuleName { get; } = "Seat Belt";

        public Violation? Apply(Observation obersvation)
        {
            if (!obersvation.IsSeatBeltFastened)
            {
                return new Violation(obersvation.PlateNumber, RuleName, Fees, "Seat Belt Not Fastened.");
            }
            else
                return null;
        }
    }

}
