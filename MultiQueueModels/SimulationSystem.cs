using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiQueueModels
{
    public class SimulationSystem
    {
        public SimulationSystem()
        {
            this.Servers = new List<Server>();
            this.InterarrivalDistribution = new List<TimeDistribution>();
            this.PerformanceMeasures = new PerformanceMeasures();
            this.SimulationTable = new List<SimulationCase>();
        }

        ///////////// INPUTS ///////////// 
        public int NumberOfServers { get; set; }
        public int StoppingNumber { get; set; }
        public List<Server> Servers { get; set; }
        public List<TimeDistribution> InterarrivalDistribution { get; set; }
        public Enums.StoppingCriteria StoppingCriteria { get; set; }
        public Enums.SelectionMethod SelectionMethod { get; set; }

        public int totalSimulationTime { get; set; }


        ///////////// OUTPUTS /////////////
        public List<SimulationCase> SimulationTable { get; set; }
        public PerformanceMeasures PerformanceMeasures { get; set; }

        public void CalcInterarrivalCummProbabilityAndRange()
        {
            decimal cumulative = 0;
            int currentRangeStart = 1;

            foreach (TimeDistribution timeDistribution in InterarrivalDistribution)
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

        public void AddServers()
        {
            this.Servers = new List<Server>();
            for (int i = 0; i < NumberOfServers; i++)
            {
                Server server = new Server();
                server.ID = i + 1;
                Servers.Add(server);
            }

        }
        public void BuildSimulationTable()
        {

            this.SimulationTable = new List<SimulationCase>();

            Random rand = new Random();

            int customerNo = 1;
            decimal NoOfWaitedCutomers = 0;
            decimal TotalTimeCustomersWaited = 0;
            int maxQueueLength = 0;

            // list to track when waiting customers will start service (leave queue)
            Queue<int> queueLeaveTimes = new Queue<int>();


            while (true)
            {
                SimulationCase simulationCase = new SimulationCase();
                simulationCase.CustomerNumber = customerNo;

                // ===== Interarrival & Arrival Time =====
                if (customerNo == 1)
                {
                    simulationCase.RandomInterArrival = 1;
                    simulationCase.InterArrival = 0;
                    simulationCase.ArrivalTime = 0;
                }
                else
                {
                    simulationCase.RandomInterArrival = rand.Next(1, 101);
                    simulationCase.InterArrival = CalcInterArrivalTime(simulationCase.RandomInterArrival);
                    simulationCase.ArrivalTime = SimulationTable[customerNo - 2].ArrivalTime + simulationCase.InterArrival;
                }

                int arrivalTime = simulationCase.ArrivalTime;

                // 🧹 Remove all customers that already started service (no longer waiting)
                while (queueLeaveTimes.Count > 0 && queueLeaveTimes.Peek() <= arrivalTime)
                    queueLeaveTimes.Dequeue();

                // ===== Server Selection =====
                simulationCase.RandomService = rand.Next(1, 101);
                Server selectedServer = null;

                switch (SelectionMethod)
                {
                    case Enums.SelectionMethod.HighestPriority:
                        selectedServer = GetHighestPriorityServer(arrivalTime);
                        break;

                    case Enums.SelectionMethod.Random:
                        selectedServer = GetRandomServer(rand, arrivalTime);
                        break;

                    case Enums.SelectionMethod.LeastUtilization:
                        selectedServer = GetLeastUtilizationServer(arrivalTime);
                        break;
                }

                // ===== Service Time & Scheduling =====
                simulationCase.ServiceTime = CalcServiceTime(selectedServer, simulationCase.RandomService);
                simulationCase.StartTime = Math.Max(simulationCase.ArrivalTime, selectedServer.FinishTime);
                simulationCase.EndTime = simulationCase.StartTime + simulationCase.ServiceTime;
                simulationCase.TimeInQueue = simulationCase.StartTime - simulationCase.ArrivalTime;
                simulationCase.AssignedServer = selectedServer;
                selectedServer.NumberOfCutomers++;

                // ===== Queue Tracking =====
                if (simulationCase.TimeInQueue > 0)
                {
                    NoOfWaitedCutomers++;
                    queueLeaveTimes.Enqueue(simulationCase.StartTime);
                }

                // update max queue length
                maxQueueLength = Math.Max(maxQueueLength, queueLeaveTimes.Count);

                TotalTimeCustomersWaited += simulationCase.TimeInQueue;

                // ===== Update server stats =====
                selectedServer.TotalWorkingTime += simulationCase.ServiceTime;
                selectedServer.FinishTime = simulationCase.EndTime;

                selectedServer.BusyIntervals.Add(new BusyInterval
                {
                    StartTime = simulationCase.StartTime,
                    EndTime = simulationCase.EndTime
                });

                SimulationTable.Add(simulationCase);

                // ===== STOPPING CRITERIA =====
                if (StoppingCriteria == Enums.StoppingCriteria.NumberOfCustomers)
                {
                    if (customerNo >= StoppingNumber)
                        break;
                }
                else if (StoppingCriteria == Enums.StoppingCriteria.SimulationEndTime)
                {
                    if (simulationCase.ArrivalTime > StoppingNumber)
                        break;
                }

                Console.WriteLine($"Cust {customerNo}: Arr={simulationCase.ArrivalTime}, ST={simulationCase.ServiceTime}, Q={queueLeaveTimes.Count}");

                customerNo++;
            }

            // ===== Final performance measures =====
            PerformanceMeasures.AverageWaitingTime = TotalTimeCustomersWaited / customerNo;
            PerformanceMeasures.MaxQueueLength = maxQueueLength;
            PerformanceMeasures.WaitingProbability = NoOfWaitedCutomers / customerNo;
            CalcServerPerformance();
        }


public void CalcServerPerformance()
{
    if (SimulationTable.Count == 0)
        return;

    totalSimulationTime = Servers.Max(s => s.FinishTime);


            foreach (Server server in Servers)
    {
        if (server.NumberOfCutomers == 0)
        {
            server.AverageServiceTime = 0;
            server.Utilization = 0;
            server.IdleProbability = 1;
            continue;
        }

        server.AverageServiceTime = (decimal) server.TotalWorkingTime / server.NumberOfCutomers;
        server.Utilization = (decimal) server.TotalWorkingTime / totalSimulationTime;
        server.IdleProbability = 1 - server.Utilization;
    }
}

        public int CalcInterArrivalTime(int RandomInterArrival)
        {
            foreach (TimeDistribution timeDistribution in InterarrivalDistribution)
            {
                if(RandomInterArrival >= timeDistribution.MinRange && RandomInterArrival <= timeDistribution.MaxRange)
                {
                    return timeDistribution.Time;
                }
            }
            return 0;
        }

        public Server GetHighestPriorityServer(int arrivalTime)
        {
            // Step 1: Check for any free server at arrival time
            foreach (Server server in Servers)
            {
                if (arrivalTime >= server.FinishTime)
                {
                    return server;
                }
            }

            // Step 2: If no server is idle, pick the one that will finish first (earliest FinishTime)
            Server earliestFinish = Servers[0];
            foreach (Server server in Servers)
            {
                if (server.FinishTime < earliestFinish.FinishTime)
                {
                    earliestFinish = server;
                }
            }

            return earliestFinish;
        }

        public Server GetRandomServer(Random rand, int arrivalTime)
        {
            // 1️⃣ Find all idle servers at current arrival time
            List<Server> idleServers = Servers
                .Where(s => s.FinishTime <= arrivalTime)
                .ToList();

            // 2️⃣ If only one idle server → return it directly
            if (idleServers.Count == 1)
            {
                return idleServers[0];
            }

            // 3️⃣ If multiple idle servers → choose one randomly
            if (idleServers.Count > 1)
            {
                int randomIndex = rand.Next(0, idleServers.Count);
                return idleServers[randomIndex];
            }

            // 4️⃣ If no idle servers → choose randomly from all servers
            int index = rand.Next(0, Servers.Count);
            return Servers[index];
        }

        public Server GetLeastUtilizationServer(int currentTime)
        {
            if (currentTime == 0)
            {
                return Servers[0];
            }

            Server leastUtilized = Servers[0];
            decimal minUtilization = (decimal)leastUtilized.TotalWorkingTime / currentTime;

            foreach (Server server in Servers)
            {
                decimal utilization = (decimal)server.TotalWorkingTime / currentTime;

                if (utilization < minUtilization)
                {
                    minUtilization = utilization;
                    leastUtilized = server;
                }
                else if (utilization == minUtilization)
                {
                    if (server.ID < leastUtilized.ID)
                        leastUtilized = server;
                }
            }

            return leastUtilized;
        }

        public int CalcServiceTime(Server server, int randomService)
        {
            foreach(TimeDistribution timeDistribution in server.TimeDistribution)
            {
                if(randomService >= timeDistribution.MinRange && randomService <= timeDistribution.MaxRange)
                {
                    return timeDistribution.Time;
                }
            }
            return 0;
        }
    }

}
