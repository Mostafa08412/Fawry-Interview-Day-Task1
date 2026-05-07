namespace Fawry_Quantam_Radar.Models
{
    public class Violation
    {
        public string PlateNumber { get; }
        public decimal Fees { get; }
        public string CauseMessage { get; }
        public string ViolatedRuleName { get; }

        public Violation(string plateNumber, string violatedRuleName, decimal fees, string causeMessage)
        {
            PlateNumber = plateNumber;
            Fees = fees;
            CauseMessage = causeMessage;
            ViolatedRuleName = violatedRuleName;
        }

        public override string ToString()
        {
            return $"{CauseMessage} : {Fees} EGP";
        }

    }

}
