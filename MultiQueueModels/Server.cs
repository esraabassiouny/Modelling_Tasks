using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiQueueModels
{


    public class BusyInterval
    {
        public int StartTime { get; set; }
        public int EndTime { get; set; }
    }
    public class Server
    {
        public Server()
        {
            this.TimeDistribution = new List<TimeDistribution>();
        }

        public List<BusyInterval> BusyIntervals { get; set; } = new List<BusyInterval>();
        public int ID { get; set; }
        public decimal IdleProbability { get; set; }
        public decimal AverageServiceTime { get; set; } 
        public decimal Utilization { get; set; }

        public List<TimeDistribution> TimeDistribution;

        //optional if needed use them
        public int FinishTime { get; set; }
        public int TotalWorkingTime { get; set; }
        public int NumberOfCutomers { get; set; }
        public void CalcServiceTimeCummProbabilityAndRange()
        {
            decimal cumulative = 0;
            int currentRangeStart = 1;


            foreach (TimeDistribution timeDistribution in TimeDistribution)
            {
                // cumulative probability
                cumulative += timeDistribution.Probability;
                timeDistribution.CummProbability = cumulative;

                // range calculation 
                timeDistribution.MinRange = currentRangeStart;
                timeDistribution.MaxRange = (int)(cumulative * 100);

                currentRangeStart = timeDistribution.MaxRange + 1;
            }
        }


    }
}
