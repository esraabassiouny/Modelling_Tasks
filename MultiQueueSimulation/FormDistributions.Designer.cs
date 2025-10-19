namespace MultiQueueSimulation
{
    partial class FormDistributions
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvInterarrival;
        private System.Windows.Forms.Label lblInterarrival;
        private System.Windows.Forms.TabControl tabControlServers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvInterarrival = new System.Windows.Forms.DataGridView();
            this.lblInterarrival = new System.Windows.Forms.Label();
            this.tabControlServers = new System.Windows.Forms.TabControl();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInterarrival)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvInterarrival
            // 
            this.dgvInterarrival.AllowUserToAddRows = false;
            this.dgvInterarrival.AllowUserToDeleteRows = false;
            this.dgvInterarrival.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInterarrival.ColumnHeadersHeight = 29;
            this.dgvInterarrival.Location = new System.Drawing.Point(16, 35);
            this.dgvInterarrival.Name = "dgvInterarrival";
            this.dgvInterarrival.ReadOnly = true;
            this.dgvInterarrival.RowHeadersWidth = 51;
            this.dgvInterarrival.Size = new System.Drawing.Size(400, 200);
            this.dgvInterarrival.TabIndex = 0;
            // 
            // lblInterarrival
            // 
            this.lblInterarrival.AutoSize = true;
            this.lblInterarrival.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInterarrival.Location = new System.Drawing.Point(12, 9);
            this.lblInterarrival.Name = "lblInterarrival";
            this.lblInterarrival.Size = new System.Drawing.Size(206, 23);
            this.lblInterarrival.TabIndex = 1;
            this.lblInterarrival.Text = "Interarrival Distribution:";
            // 
            // tabControlServers
            // 
            this.tabControlServers.Location = new System.Drawing.Point(16, 295);
            this.tabControlServers.Name = "tabControlServers";
            this.tabControlServers.SelectedIndex = 0;
            this.tabControlServers.Size = new System.Drawing.Size(600, 300);
            this.tabControlServers.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(12, 258);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "Service Distribution:";
            // 
            // FormDistributions
            // 
            this.ClientSize = new System.Drawing.Size(734, 624);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvInterarrival);
            this.Controls.Add(this.lblInterarrival);
            this.Controls.Add(this.tabControlServers);
            this.Name = "FormDistributions";
            this.Text = "Distributions Viewer";
            this.Load += new System.EventHandler(this.FormDistributions_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInterarrival)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label1;
    }
}
