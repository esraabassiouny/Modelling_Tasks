using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MultiQueueModels;

namespace MultiQueueSimulation
{
    public partial class FormDistributions : Form
    {
        private SimulationSystem system;

        public FormDistributions(SimulationSystem system)
        {
            InitializeComponent();
            this.system = system;
        }

        private void FormDistributions_Load(object sender, EventArgs e)
        {
            DisplayDistributions();
        }

        private void DisplayDistributions()
        {
            if (system == null)
            {
                MessageBox.Show("No simulation system loaded.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 🔹 Interarrival Distribution
            DataTable dtInterarrival = new DataTable();
            dtInterarrival.Columns.Add("Time");
            dtInterarrival.Columns.Add("Probability");

            foreach (var dist in system.InterarrivalDistribution)
                dtInterarrival.Rows.Add(dist.Time, dist.Probability);

            dgvInterarrival.DataSource = dtInterarrival;
            MakeReadOnlyTable(dgvInterarrival);

            // 🔹 Service Distributions for each Server
            tabControlServers.TabPages.Clear();
            foreach (var server in system.Servers)
            {
                DataTable dtService = new DataTable();
                dtService.Columns.Add("Time");
                dtService.Columns.Add("Probability");

                foreach (var dist in server.TimeDistribution)
                    dtService.Rows.Add(dist.Time, dist.Probability);

                DataGridView dgv = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    DataSource = dtService,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false,
                    AllowUserToResizeColumns = true,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };

                TabPage tabPage = new TabPage($"Server {server.ID}");
                tabPage.Controls.Add(dgv);
                tabControlServers.TabPages.Add(tabPage);
            }
        }

        private void MakeReadOnlyTable(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToResizeColumns = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
