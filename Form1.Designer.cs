namespace ResponsiJunproAL
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbDeveloper;
        private System.Windows.Forms.Label lblDevName;
        private System.Windows.Forms.TextBox txtDevName;
        private System.Windows.Forms.Label lblProject;
        private System.Windows.Forms.ComboBox cmbProject;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;

        private System.Windows.Forms.GroupBox gbKinerja;
        private System.Windows.Forms.Label lblFeatures;
        private System.Windows.Forms.TextBox txtFeatures;
        private System.Windows.Forms.Label lblBugs;
        private System.Windows.Forms.TextBox txtBugs;

        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;

        private System.Windows.Forms.Label lblPerforma;
        private System.Windows.Forms.DataGridView dgvPerforma;
        private System.Windows.Forms.Label lblProyek;
        private System.Windows.Forms.DataGridView dgvProyek;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbDeveloper = new System.Windows.Forms.GroupBox();
            this.lblDevName = new System.Windows.Forms.Label();
            this.txtDevName = new System.Windows.Forms.TextBox();
            this.lblProject = new System.Windows.Forms.Label();
            this.cmbProject = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.gbKinerja = new System.Windows.Forms.GroupBox();
            this.lblFeatures = new System.Windows.Forms.Label();
            this.txtFeatures = new System.Windows.Forms.TextBox();
            this.lblBugs = new System.Windows.Forms.Label();
            this.txtBugs = new System.Windows.Forms.TextBox();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblPerforma = new System.Windows.Forms.Label();
            this.dgvPerforma = new System.Windows.Forms.DataGridView();
            this.lblProyek = new System.Windows.Forms.Label();
            this.dgvProyek = new System.Windows.Forms.DataGridView();
            this.gbDeveloper.SuspendLayout();
            this.gbKinerja.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPerforma)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProyek)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(350, 25);
            this.lblTitle.Text = "Developer Team Performance Tracker";

            // gbDeveloper
            this.gbDeveloper.Controls.Add(this.cmbStatus);
            this.gbDeveloper.Controls.Add(this.lblStatus);
            this.gbDeveloper.Controls.Add(this.cmbProject);
            this.gbDeveloper.Controls.Add(this.lblProject);
            this.gbDeveloper.Controls.Add(this.txtDevName);
            this.gbDeveloper.Controls.Add(this.lblDevName);
            this.gbDeveloper.Location = new System.Drawing.Point(20, 55);
            this.gbDeveloper.Name = "gbDeveloper";
            this.gbDeveloper.Size = new System.Drawing.Size(360, 125);
            this.gbDeveloper.TabIndex = 0;
            this.gbDeveloper.TabStop = false;
            this.gbDeveloper.Text = "DEVELOPER DATA";

            this.lblDevName.AutoSize = true;
            this.lblDevName.Location = new System.Drawing.Point(15, 30);
            this.lblDevName.Text = "Developer Name";

            this.txtDevName.Location = new System.Drawing.Point(135, 27);
            this.txtDevName.Name = "txtDevName";
            this.txtDevName.Size = new System.Drawing.Size(205, 23);

            this.lblProject.AutoSize = true;
            this.lblProject.Location = new System.Drawing.Point(15, 60);
            this.lblProject.Text = "Select Project";

            this.cmbProject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProject.FormattingEnabled = true;
            this.cmbProject.Location = new System.Drawing.Point(135, 57);
            this.cmbProject.Name = "cmbProject";
            this.cmbProject.Size = new System.Drawing.Size(205, 23);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(15, 90);
            this.lblStatus.Text = "Contract Status";

            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(135, 87);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(205, 23);

            // gbKinerja
            this.gbKinerja.Controls.Add(this.txtBugs);
            this.gbKinerja.Controls.Add(this.lblBugs);
            this.gbKinerja.Controls.Add(this.txtFeatures);
            this.gbKinerja.Controls.Add(this.lblFeatures);
            this.gbKinerja.Location = new System.Drawing.Point(400, 55);
            this.gbKinerja.Name = "gbKinerja";
            this.gbKinerja.Size = new System.Drawing.Size(340, 125);
            this.gbKinerja.TabIndex = 1;
            this.gbKinerja.TabStop = false;
            this.gbKinerja.Text = "PERFORMANCE DATA";

            this.lblFeatures.AutoSize = true;
            this.lblFeatures.Location = new System.Drawing.Point(15, 35);
            this.lblFeatures.Text = "Features Done";

            this.txtFeatures.Location = new System.Drawing.Point(125, 32);
            this.txtFeatures.Name = "txtFeatures";
            this.txtFeatures.Size = new System.Drawing.Size(195, 23);

            this.lblBugs.AutoSize = true;
            this.lblBugs.Location = new System.Drawing.Point(15, 70);
            this.lblBugs.Text = "Bug Count";

            this.txtBugs.Location = new System.Drawing.Point(125, 67);
            this.txtBugs.Name = "txtBugs";
            this.txtBugs.Size = new System.Drawing.Size(195, 23);

            // Buttons
            this.btnInsert.Location = new System.Drawing.Point(20, 195);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(110, 32);
            this.btnInsert.Text = "INSERT";
            this.btnInsert.UseVisualStyleBackColor = true;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);

            this.btnUpdate.Location = new System.Drawing.Point(145, 195);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(110, 32);
            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new System.Drawing.Point(270, 195);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 32);
            this.btnDelete.Text = "DELETE";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // dgvPerforma
            this.lblPerforma.AutoSize = true;
            this.lblPerforma.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPerforma.Location = new System.Drawing.Point(20, 240);
            this.lblPerforma.Text = "TEAM PERFORMANCE LIST";

            this.dgvPerforma.AllowUserToAddRows = false;
            this.dgvPerforma.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPerforma.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPerforma.Location = new System.Drawing.Point(20, 260);
            this.dgvPerforma.Name = "dgvPerforma";
            this.dgvPerforma.ReadOnly = true;
            this.dgvPerforma.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPerforma.Size = new System.Drawing.Size(720, 175);
            this.dgvPerforma.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPerforma_CellClick);

            // dgvProyek
            this.lblProyek.AutoSize = true;
            this.lblProyek.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProyek.Location = new System.Drawing.Point(20, 448);
            this.lblProyek.Text = "PROJECT LIST";

            this.dgvProyek.AllowUserToAddRows = false;
            this.dgvProyek.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProyek.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProyek.Location = new System.Drawing.Point(20, 468);
            this.dgvProyek.Name = "dgvProyek";
            this.dgvProyek.ReadOnly = true;
            this.dgvProyek.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProyek.Size = new System.Drawing.Size(720, 145);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 630);
            this.Controls.Add(this.dgvProyek);
            this.Controls.Add(this.lblProyek);
            this.Controls.Add(this.dgvPerforma);
            this.Controls.Add(this.lblPerforma);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.gbKinerja);
            this.Controls.Add(this.gbDeveloper);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Developer Team Performance Tracker";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.gbDeveloper.ResumeLayout(false);
            this.gbDeveloper.PerformLayout();
            this.gbKinerja.ResumeLayout(false);
            this.gbKinerja.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPerforma)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProyek)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}