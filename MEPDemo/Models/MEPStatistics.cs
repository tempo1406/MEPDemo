using System.Collections.Generic;

namespace MEPDemo.Models
{
    public class MEPStatistics
    {
        public int TotalPipes { get; set; }
        public int TotalFittings { get; set; }
        public double TotalPipeLengthMeters { get; set; }
        public List<SystemTypeStatistics> SystemStatistics { get; set; }

        public MEPStatistics()
        {
            SystemStatistics = new List<SystemTypeStatistics>();
        }
    }

    public class SystemTypeStatistics
    {
        public string SystemName { get; set; }
        public int PipeCount { get; set; }
        public int FittingCount { get; set; }
        public double TotalLengthMeters { get; set; }
    }
}
