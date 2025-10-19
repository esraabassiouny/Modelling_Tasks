using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using MultiQueueModels;
using MultiQueueTesting;

namespace MultiQueueSimulation
{
    public partial class Form1 : Form
    {
        private SimulationSystem system;
        private string testCaseFileName = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnSimulate.Enabled = false;
            btnTest.Enabled = false;
            btnViewDistributions.Enabled = false;
        }

        // ✅ NEW FUNCTION — Reset everything before loading or simulating
        private void ResetSimulationView()
        {
            dgvSimulationTable.DataSource = null;
            dgvServerPerformance.DataSource = null;
            panelCharts.Controls.Clear();

            lblAvgWaitTime.Text = "Avg Waiting Time:";
            lblWaitProb.Text = "Waiting Probability:";
            lblMaxQueue.Text = "Max Queue Length:";

            system = null;
            testCaseFileName = null;
        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // ✅ Reset everything before loading a new file
                    ResetSimulationView();

                    string fullPath = openFileDialog.FileName;
                    testCaseFileName = Path.GetFileName(fullPath);

                    system = FileReader.ReadInputFile(fullPath);

                    txtNumServers.Text = system.NumberOfServers.ToString();
                    txtStoppingNum.Text = system.StoppingNumber.ToString();
                    txtStoppingCriteria.Text = system.StoppingCriteria.ToString();
                    txtSelectionMethod.Text = system.SelectionMethod.ToString();

                    MessageBox.Show(
                        $"Input file '{testCaseFileName}' loaded successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    btnSimulate.Enabled = true;
                    btnViewDistributions.Enabled = true;
                }
                catch (Exception ex)
                {
                    ResetSimulationView();
                    MessageBox.Show($"Error reading file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnSimulate.Enabled = false;
                }
            }
        }

        private bool TryReadSystemFromUI(out SimulationSystem newSystem)
        {
            newSystem = system;

            if (newSystem == null)
            {
                MessageBox.Show("Cannot run simulation. Load an input file first.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            try
            {
                newSystem.NumberOfServers = int.Parse(txtNumServers.Text);
                newSystem.StoppingNumber = int.Parse(txtStoppingNum.Text);

                if (!Enum.TryParse(txtStoppingCriteria.Text, true, out Enums.StoppingCriteria criteria))
                {
                    MessageBox.Show($"Invalid Stopping Criteria: {txtStoppingCriteria.Text}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                newSystem.StoppingCriteria = criteria;

                if (!Enum.TryParse(txtSelectionMethod.Text, true, out Enums.SelectionMethod method))
                {
                    MessageBox.Show($"Invalid Selection Method: {txtSelectionMethod.Text}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                newSystem.SelectionMethod = method;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Input Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnSimulate_Click(object sender, EventArgs e)
        {
            if (!TryReadSystemFromUI(out SimulationSystem currentSystem))
                return;

            try
            {
                dgvSimulationTable.DataSource = null;
                dgvServerPerformance.DataSource = null;
                panelCharts.Controls.Clear();

                currentSystem.CalcInterarrivalCummProbabilityAndRange();

                foreach (var server in currentSystem.Servers)
                    server.CalcServiceTimeCummProbabilityAndRange();

                currentSystem.BuildSimulationTable();

                DisplaySimulationTable();
                DisplayPerformanceMeasures();
                DrawServerBusyCharts();
                
                MessageBox.Show("Simulation completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnTest.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Simulation Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplaySimulationTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("CustomerNumber");
            dt.Columns.Add("RandInterArrival");
            dt.Columns.Add("InterArrival");
            dt.Columns.Add("ArrivalTime");
            dt.Columns.Add("RandService");
            dt.Columns.Add("ServiceTime");
            dt.Columns.Add("AssignedServer");
            dt.Columns.Add("StartTime");
            dt.Columns.Add("EndTime");
            dt.Columns.Add("TimeInQueue");

            foreach (var simulationCase in system.SimulationTable)
            {
                dt.Rows.Add(
                    simulationCase.CustomerNumber,
                    simulationCase.RandomInterArrival,
                    simulationCase.InterArrival,
                    simulationCase.ArrivalTime,
                    simulationCase.RandomService,
                    simulationCase.ServiceTime,
                    simulationCase.AssignedServer.ID,
                    simulationCase.StartTime,
                    simulationCase.EndTime,
                    simulationCase.TimeInQueue
                );
            }

            dgvSimulationTable.DataSource = dt;
        }

        private void DisplayPerformanceMeasures()
        {
            lblAvgWaitTime.Text = $"Avg Waiting Time: {system.PerformanceMeasures.AverageWaitingTime:F3}";
            lblWaitProb.Text = $"Waiting Probability: {system.PerformanceMeasures.WaitingProbability:P2}";
            lblMaxQueue.Text = $"Max Queue Length: {system.PerformanceMeasures.MaxQueueLength}";

            DataTable dtServer = new DataTable();
            dtServer.Columns.Add("Server ID");
            dtServer.Columns.Add("Utilization", typeof(decimal));
            dtServer.Columns.Add("Idle Probability", typeof(decimal));
            dtServer.Columns.Add("Avg Service Time", typeof(decimal));

            foreach (var server in system.Servers)
            {
                dtServer.Rows.Add(
                    server.ID,
                    server.Utilization,
                    server.IdleProbability,
                    server.AverageServiceTime
                );
            }

            dgvServerPerformance.DataSource = dtServer;
        }

        private void DrawServerBusyCharts()
        {
            int simulationTime = system.totalSimulationTime;
            panelCharts.Controls.Clear();

            int chartWidth = 1120;
            int chartHeight = 250;
            int topMargin = 10;
            int verticalSpacing = 30;
            int index = 0;

            foreach (var server in system.Servers)
            {
                Chart chart = new Chart();
                chart.Width = chartWidth;
                chart.Height = chartHeight;
                chart.Top = index * (chartHeight + verticalSpacing) + topMargin;
                chart.Left = 10;

                ChartArea area = new ChartArea();
                area.AxisX.Minimum = 0;
                area.AxisX.Maximum = simulationTime;
                area.AxisX.Title = "Time";
                area.AxisY.Title = $"Server {server.ID} Busy (1) / Idle (0)";
                area.AxisY.Minimum = 0;
                area.AxisY.Maximum = 1.2;
                area.AxisY.Interval = 1;
                area.AxisY.MajorGrid.LineColor = Color.LightGray;
                chart.ChartAreas.Add(area);

                Series series = new Series($"Server {server.ID}")
                {
                    ChartType = SeriesChartType.StepLine,
                    BorderWidth = 3,
                    Color = GetServerColor(server.ID)
                };

                int currentTime = 0;
                foreach (var interval in server.BusyIntervals)
                {
                    if (interval.StartTime > currentTime)
                    {
                        series.Points.AddXY(currentTime, 0);
                        series.Points.AddXY(interval.StartTime, 0);
                    }

                    series.Points.AddXY(interval.StartTime, 1);
                    series.Points.AddXY(interval.EndTime, 1);

                    currentTime = interval.EndTime;
                }

                if (currentTime < simulationTime)
                {
                    series.Points.AddXY(currentTime, 0);
                    series.Points.AddXY(simulationTime, 0);
                }

                chart.Series.Add(series);

                chart.Titles.Add(new Title($"Server {server.ID} Busy Time Chart")
                {
                    Font = new Font("Arial", 12, FontStyle.Bold)
                });

                panelCharts.Controls.Add(chart);
                index++;
            }
        }

        private Color GetServerColor(int serverId)
        {
            Color[] colors = { Color.Blue, Color.Green, Color.Red, Color.Orange, Color.Purple, Color.Teal, Color.Magenta };
            return colors[(serverId - 1) % colors.Length];
        }

        private void btnViewDistributions_Click(object sender, EventArgs e)
        {
            if (system == null)
            {
                MessageBox.Show("Please load a file first before viewing distributions.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FormDistributions distForm = new FormDistributions(system);
            distForm.ShowDialog();
        }

        private void btnTestSimulation_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(testCaseFileName))
            {
                string result = TestingManager.Test(system, testCaseFileName);
                MessageBox.Show(result, "Simulation Test Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Testing skipped: Only available when a file is loaded.", "Note", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        


    }
}
