using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MultiQueueModels;

namespace MultiQueueSimulation
{
    public static class FileReader
    {
        public static SimulationSystem ReadInputFile(string filePath)
        {
            SimulationSystem system = new SimulationSystem();
            string[] lines = File.ReadAllLines(filePath);

            // State variables for parsing
            string currentSection = "";
            List<TimeDistribution> interarrivalDist = new List<TimeDistribution>();
            List<List<TimeDistribution>> serviceDists = new List<List<TimeDistribution>>();

            foreach (string line in lines)
            {
                string trimmedLine = line.Trim();

                if (string.IsNullOrEmpty(trimmedLine))
                    continue;

                if (trimmedLine.StartsWith("NumberOfServers"))
                    currentSection = "NumberOfServers";
                else if (trimmedLine.StartsWith("StoppingNumber"))
                    currentSection = "StoppingNumber";
                else if (trimmedLine.StartsWith("StoppingCriteria"))
                    currentSection = "StoppingCriteria";
                else if (trimmedLine.StartsWith("SelectionMethod"))
                    currentSection = "SelectionMethod";
                else if (trimmedLine.StartsWith("InterarrivalDistribution"))
                    currentSection = "InterarrivalDistribution";
                else if (trimmedLine.StartsWith("ServiceDistribution_Server"))
                {
                    currentSection = "ServiceDistribution_Server";
                    serviceDists.Add(new List<TimeDistribution>());
                }
                else
                {
                    // Process data line
                    try
                    {
                        switch (currentSection)
                        {
                            case "NumberOfServers":
                                system.NumberOfServers = int.Parse(trimmedLine);
                                // Initialize servers list immediately after reading count
                                system.AddServers();
                                currentSection = ""; // Clear section after reading single value
                                break;
                            case "StoppingNumber":
                                system.StoppingNumber = int.Parse(trimmedLine);
                                currentSection = "";
                                break;
                            case "StoppingCriteria":
                                system.StoppingCriteria = (Enums.StoppingCriteria)int.Parse(trimmedLine);
                                currentSection = "";
                                break;
                            case "SelectionMethod":
                                system.SelectionMethod = (Enums.SelectionMethod)int.Parse(trimmedLine);
                                currentSection = "";
                                break;
                            case "InterarrivalDistribution":
                                interarrivalDist.Add(ParseTimeDistribution(trimmedLine));
                                break;
                            case "ServiceDistribution_Server":
                                serviceDists.Last().Add(ParseTimeDistribution(trimmedLine));
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new FormatException($"Error parsing line in section {currentSection}: '{line}'. Details: {ex.Message}");
                    }
                }
            }

            // Finalize system object
            system.InterarrivalDistribution = interarrivalDist;

            // Assign service distributions to servers
            if (system.Servers.Count != serviceDists.Count)
            {
                throw new InvalidDataException("The number of ServiceDistribution sections in the file does not match the NumberOfServers.");
            }

            for (int i = 0; i < system.Servers.Count; i++)
            {
                system.Servers[i].TimeDistribution = serviceDists[i];
            }

            return system;
        }

        private static TimeDistribution ParseTimeDistribution(string line)
        {
            string[] parts = line.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 2)
            {
                throw new FormatException($"Distribution line format invalid. Expected 'Time, Probability', got: {line}");
            }

            return new TimeDistribution
            {
                Time = int.Parse(parts[0]),
                Probability = decimal.Parse(parts[1])
            };
        }
    }
}