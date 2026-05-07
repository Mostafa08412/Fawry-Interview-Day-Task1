using Fawry_Quantam_Radar.Abstractions;

namespace Fawry_Quantam_Radar.Models
{
    public class SpeedRule : IRule
    {
        public decimal Fees { get; } = 300;

        public string RuleName { get; } = "Speed";


        public Violation? Apply(Observation obersvation)
        {
            if (obersvation.Speed > 80)
            {
                return new Violation(obersvation.PlateNumber, RuleName, Fees, $"Speed of {obersvation.Speed} exceeded max allowed 80");
            }
            else
                return null;
        }
    }

}
