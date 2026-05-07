using System.Text;

namespace Fawry_Quantam_Radar.Models
{
    public class Fine
    {

        public string PlateNumber { get; }

        public decimal TotalAmount { get; }

        public List<Violation> Violations { get; }

        public Fine(string plateNumber, List<Violation> violations)
        {
            PlateNumber = plateNumber;
            Violations = violations;
            TotalAmount = violations.Sum(x => x.Fees);
        }

        public override string ToString()
        {
            StringBuilder violationsText = new StringBuilder();

            foreach (var violation in Violations)
            {
                violationsText.AppendLine(violation.ToString());
            }

            return $"Fine for Car {PlateNumber}:\n"
                + $"Total Amount: {TotalAmount}\n"
                + violationsText;
        }
    }

}
