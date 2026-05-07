using Fawry_Quantam_Radar.Models;

namespace Fawry_Quantam_Radar.Abstractions
{
    public interface IRule
    {
        decimal Fees { get; }

        string RuleName { get; }

        Violation? Apply(Observation obersvation);

    }
}
