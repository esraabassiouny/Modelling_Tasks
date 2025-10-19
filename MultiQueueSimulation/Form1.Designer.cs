using System.Drawing;
using System.Windows.Forms;

namespace MultiQueueSimulation
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // ✅ Controls
        private System.Windows.Forms.Button btnLoadFile;
        private System.Windows.Forms.Button btnSimulate;
        private System.Windows.Forms.TextBox txtNumServers;
        private System.Windows.Forms.TextBox txtStoppingNum;
        private System.Windows.Forms.TextBox txtStoppingCriteria;
        private System.Windows.Forms.TextBox txtSelectionMethod;
        private System.Windows.Forms.Label lblAvgWaitTime;
        private System.Windows.Forms.Label lblWaitProb;
        private System.Windows.Forms.Label lblMaxQueue;
        private System.Windows.Forms.DataGridView dgvSimulationTable;
        private System.Windows.Forms.DataGridView dgvServerPerformance;
        private System.Windows.Forms.Panel panelCharts;
        private System.Windows.Forms.Label lblNumServers;
        private System.Windows.Forms.Label lblStoppingNum;
        private System.Windows.Forms.Label lblStoppingCriteria;
        private System.Windows.Forms.Label lblSelectionMethod;
        private System.Windows.Forms.Button btnViewDistributions;
        private System.Windows.Forms.Button btnTest;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnLoadFile = new System.Windows.Forms.Button();
            this.btnSimulate = new System.Windows.Forms.Button();
            this.btnViewDistributions = new System.Windows.Forms.Button();
            this.btnTest = new System.Windows.Forms.Button();
            this.txtNumServers = new System.Windows.Forms.TextBox();
            this.txtStoppingNum = new System.Windows.Forms.TextBox();
            this.txtStoppingCriteria = new System.Windows.Forms.TextBox();
            this.txtSelectionMethod = new System.Windows.Forms.TextBox();
            this.lblNumServers = new System.Windows.Forms.Label();
            this.lblStoppingNum = new System.Windows.Forms.Label();
            this.lblStoppingCriteria = new System.Windows.Forms.Label();
            this.lblSelectionMethod = new System.Windows.Forms.Label();
            this.lblAvgWaitTime = new System.Windows.Forms.Label();
            this.lblWaitProb = new System.Windows.Forms.Label();
            this.lblMaxQueue = new System.Windows.Forms.Label();
            this.dgvSimulationTable = new System.Windows.Forms.DataGridView();
            this.dgvServerPerformance = new System.Windows.Forms.DataGridView();
            this.panelCharts = new System.Windows.Forms.Panel();

            ((System.ComponentModel.ISupportInitialize)(this.dgvSimulationTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServerPerformance)).BeginInit();
            this.SuspendLayout();

            // === Buttons ===
            int btnTop = 20;
            int btnLeft = 20;

            this.btnLoadFile.Location = new System.Drawing.Point(btnLeft, btnTop);
            this.btnLoadFile.Size = new System.Drawing.Size(110, 35);
            this.btnLoadFile.Text = "Load File";
            this.btnLoadFile.Click += new System.EventHandler(this.btnLoadFile_Click);

            btnLeft += 120;
            this.btnSimulate.Location = new System.Drawing.Point(btnLeft, btnTop);
            this.btnSimulate.Size = new System.Drawing.Size(110, 35);
            this.btnSimulate.Text = "Simulate";
            this.btnSimulate.Click += new System.EventHandler(this.btnSimulate_Click);

            btnLeft += 120;
            this.btnViewDistributions.Location = new System.Drawing.Point(btnLeft, btnTop);
            this.btnViewDistributions.Size = new System.Drawing.Size(150, 35);
            this.btnViewDistributions.Text = "View Distributions";
            this.btnViewDistributions.Click += new System.EventHandler(this.btnViewDistributions_Click);

            btnLeft += 160;
            this.btnTest.Location = new System.Drawing.Point(1180, btnTop);
            this.btnTest.Size = new System.Drawing.Size(150, 35);
            this.btnTest.Text = "Test";
            this.btnTest.Click += new System.EventHandler(this.btnTestSimulation_Click);

            // === Input Fields on Same Row ===
            int baseTop = 25;
            int left = 520; // start inputs after buttons

            // Number of Servers
            this.lblNumServers.Text = "Servers:";
            this.lblNumServers.Location = new System.Drawing.Point(left, baseTop + 5);
            this.txtNumServers.Location = new System.Drawing.Point(left + 60, baseTop);
            this.txtNumServers.Width = 50;

            // Stopping Number
            left += 130;
            this.lblStoppingNum.Text = "Stop Num:";
            this.lblStoppingNum.Location = new System.Drawing.Point(left, baseTop + 5);
            this.txtStoppingNum.Location = new System.Drawing.Point(left + 75, baseTop);
            this.txtStoppingNum.Width = 60;

            // Stopping Criteria
            left += 160;
            this.lblStoppingCriteria.Text = "Criteria:";
            this.lblStoppingCriteria.Location = new System.Drawing.Point(left, baseTop + 5);
            this.txtStoppingCriteria.Location = new System.Drawing.Point(left + 60, baseTop);
            this.txtStoppingCriteria.Width = 100;

            // Selection Method
            left += 180;
            this.lblSelectionMethod.Text = "Method:";
            this.lblSelectionMethod.Location = new System.Drawing.Point(left, baseTop + 5);
            this.txtSelectionMethod.Location = new System.Drawing.Point(left + 60, baseTop);
            this.txtSelectionMethod.Width = 120;

            // === Performance Labels ===
            int top = 70;
            this.lblAvgWaitTime.Location = new System.Drawing.Point(20, top);
            this.lblAvgWaitTime.Size = new System.Drawing.Size(250, 25);
            this.lblAvgWaitTime.Text = "Avg Waiting Time:";

            this.lblWaitProb.Location = new System.Drawing.Point(280, top);
            this.lblWaitProb.Size = new System.Drawing.Size(250, 25);
            this.lblWaitProb.Text = "Waiting Probability:";

            this.lblMaxQueue.Location = new System.Drawing.Point(540, top);
            this.lblMaxQueue.Size = new System.Drawing.Size(200, 25);
            this.lblMaxQueue.Text = "Max Queue Length:";

            // === Tables ===
            int tableTop = top + 40;

            this.dgvSimulationTable.Location = new System.Drawing.Point(20, tableTop);
            this.dgvSimulationTable.Size = new System.Drawing.Size(800, 300);
            this.dgvSimulationTable.ReadOnly = true;
            this.dgvSimulationTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSimulationTable.BackgroundColor = System.Drawing.Color.White;
            this.dgvSimulationTable.BorderStyle = BorderStyle.FixedSingle;

            this.dgvServerPerformance.Location = new System.Drawing.Point(840, tableTop);
            this.dgvServerPerformance.Size = new System.Drawing.Size(500, 300);
            this.dgvServerPerformance.ReadOnly = true;
            this.dgvServerPerformance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvServerPerformance.BackgroundColor = System.Drawing.Color.White;
            this.dgvServerPerformance.BorderStyle = BorderStyle.FixedSingle;

            // === Panel for Charts ===
            this.panelCharts.Location = new System.Drawing.Point(20, tableTop + 320);
            this.panelCharts.Size = new System.Drawing.Size(1120, 350);
            this.panelCharts.BorderStyle = BorderStyle.FixedSingle;
            this.panelCharts.AutoScroll = true;
            this.panelCharts.BackColor = Color.WhiteSmoke;
            this.panelCharts.Anchor = ((System.Windows.Forms.AnchorStyles)
                ((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));

            // === Form Layout ===
            this.ClientSize = new System.Drawing.Size(1380, 800);
            this.Controls.Add(this.btnLoadFile);
            this.Controls.Add(this.btnSimulate);
            this.Controls.Add(this.btnViewDistributions);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.txtNumServers);
            this.Controls.Add(this.txtStoppingNum);
            this.Controls.Add(this.txtStoppingCriteria);
            this.Controls.Add(this.txtSelectionMethod);
            this.Controls.Add(this.lblNumServers);
            this.Controls.Add(this.lblStoppingNum);
            this.Controls.Add(this.lblStoppingCriteria);
            this.Controls.Add(this.lblSelectionMethod);
            this.Controls.Add(this.lblAvgWaitTime);
            this.Controls.Add(this.lblWaitProb);
            this.Controls.Add(this.lblMaxQueue);
            this.Controls.Add(this.dgvSimulationTable);
            this.Controls.Add(this.dgvServerPerformance);
            this.Controls.Add(this.panelCharts);

            this.Name = "Form1";
            this.Text = "MultiQueue Simulation";
            this.Load += new System.EventHandler(this.Form1_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvSimulationTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServerPerformance)).EndInit();
            this.ResumeLayout(false);
        }

    }
}

