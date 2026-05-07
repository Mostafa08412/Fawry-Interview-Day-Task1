using Fawry_Quantam_Radar.Enums;
using Fawry_Quantam_Radar.Models;

namespace Fawry_Quantam_Radar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var rule1 = new SeatBeltRule();

            var rule2 = new SpeedRule();

            var radar = new Radar(rules: [rule1, rule2]);

            var obs1 = new Observation("ABCD0-123", CarType.TRUCK, DateTime.Now, 90, false);

            var obs2 = new Observation("ATCD0-123", CarType.PRIVATE, DateTime.Now, 120, true);

            radar.RecordObservation(obs1);

            radar.RecordObservation(obs2);

            radar.GetAllFines();

            Console.WriteLine();

            radar.GetAllViolatedRules();
        }
    }
}
