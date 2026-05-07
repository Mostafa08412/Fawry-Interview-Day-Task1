using Fawry_Quantam_Radar.Abstractions;
using Fawry_Quantam_Radar.Models;

namespace Fawry_Quantam_Radar
{
    public class Radar
    {
        public Radar(List<IRule> rules)
        {
            Rules = rules;
            Fines = new List<Fine>();
        }

        public List<IRule> Rules { get; }


        public List<Fine> Fines { get; }


        public void RecordObservation(Observation observation)
        {
            List<Violation> _violations = new List<Violation>();

            foreach (var rule in Rules)
            {
                Violation? violation = rule.Apply(observation);

                if (violation != null)
                    _violations.Add(violation);
            }

            if (_violations.Count() != 0)
            {
                var fine = new Fine(plateNumber: observation.PlateNumber, violations: _violations);

                Fines.Add(fine);

                Console.WriteLine(fine);
            }

        }

        public void GetAllFines()
        {
            Console.WriteLine("==== Total Recorded Fines ====");
            foreach (var fine in Fines)
                Console.WriteLine($"Plate Number: {fine.PlateNumber}  Total Amount: {fine.TotalAmount}");
        }

        public void GetAllViolatedRules()
        {
            Console.WriteLine("==== Total Violated Rules ====");

            var violations = Fines.SelectMany(X => X.Violations);

            var groupedViolations = violations.GroupBy(X => X.ViolatedRuleName)
                .Select(x => new { RuleName = x.Key, ViolationsCount = x.Count() });


            foreach (var g in groupedViolations)
            {
                Console.WriteLine($"[Rule: {g.RuleName}] [Total Violations: {g.ViolationsCount}]");
            }


        }

    }

}
