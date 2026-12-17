namespace responsi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblJudul = new Label();
            lblSubJudul = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            gbDeveloper = new GroupBox();
            gbKinerja = new GroupBox();
            gbPerforma = new GroupBox();
            txtNama = new TextBox();
            cmbProyek = new ComboBox();
            cmbStatus = new ComboBox();
            nudFitur = new NumericUpDown();
            nudBug = new NumericUpDown();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvData = new DataGridView();
            gbDeveloper.SuspendLayout();
            gbKinerja.SuspendLayout();
            gbPerforma.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudFitur).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBug).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblJudul.Location = new Point(20, 12);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(840, 40);
            lblJudul.Text = "Developer Team Performance Tracker";
            lblJudul.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubJudul
            // 
            lblSubJudul.Location = new Point(20, 52);
            lblSubJudul.Name = "lblSubJudul";
            lblSubJudul.Size = new Size(840, 25);
            lblSubJudul.Text = "Aplikasi Pencatatan Kinerja dan Gaji Developer";
            lblSubJudul.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 33);
            label1.Name = "label1";
            label1.Text = "Nama Developer :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 68);
            label2.Name = "label2";
            label2.Text = "Pilih Proyek :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 102);
            label3.Name = "label3";
            label3.Text = "Status Kontrak :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 30);
            label4.Name = "label4";
            label4.Text = "Fitur Selesai :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 64);
            label5.Name = "label5";
            label5.Text = "Jumlah Bug :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(270, 30);
            label6.Name = "label6";
            label6.Text = "(Jumlah fitur yang diselesaikan)";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(270, 64);
            label7.Name = "label7";
            label7.Text = "(Jumlah bug yang ditemukan)";
            // 
            // gbDeveloper
            // 
            gbDeveloper.Controls.Add(label1);
            gbDeveloper.Controls.Add(label2);
            gbDeveloper.Controls.Add(label3);
            gbDeveloper.Controls.Add(txtNama);
            gbDeveloper.Controls.Add(cmbProyek);
            gbDeveloper.Controls.Add(cmbStatus);
            gbDeveloper.Location = new Point(20, 95);
            gbDeveloper.Name = "gbDeveloper";
            gbDeveloper.Size = new Size(840, 140);
            gbDeveloper.TabStop = false;
            gbDeveloper.Text = "DATA DEVELOPER";
            // 
            // gbKinerja
            // 
            gbKinerja.Controls.Add(label4);
            gbKinerja.Controls.Add(label5);
            gbKinerja.Controls.Add(label6);
            gbKinerja.Controls.Add(label7);
            gbKinerja.Controls.Add(nudFitur);
            gbKinerja.Controls.Add(nudBug);
            gbKinerja.Location = new Point(20, 245);
            gbKinerja.Name = "gbKinerja";
            gbKinerja.Size = new Size(840, 100);
            gbKinerja.TabStop = false;
            gbKinerja.Text = "DATA KINERJA";
            // 
            // gbPerforma
            // 
            gbPerforma.Controls.Add(dgvData);
            gbPerforma.Location = new Point(20, 410);
            gbPerforma.Name = "gbPerforma";
            gbPerforma.Size = new Size(840, 230);
            gbPerforma.TabStop = false;
            gbPerforma.Text = "DAFTAR PERFORMA TIM";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(160, 30);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(280, 27);
            txtNama.TabIndex = 0;
            // 
            // cmbProyek
            // 
            cmbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProyek.FormattingEnabled = true;
            cmbProyek.Location = new Point(160, 64);
            cmbProyek.Name = "cmbProyek";
            cmbProyek.Size = new Size(280, 28);
            cmbProyek.TabIndex = 1;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(160, 99);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(280, 28);
            cmbStatus.TabIndex = 2;
            // 
            // nudFitur
            // 
            nudFitur.Location = new Point(160, 28);
            nudFitur.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudFitur.Name = "nudFitur";
            nudFitur.Size = new Size(90, 27);
            nudFitur.TabIndex = 3;
            // 
            // nudBug
            // 
            nudBug.Location = new Point(160, 62);
            nudBug.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudBug.Name = "nudBug";
            nudBug.Size = new Size(90, 27);
            nudBug.TabIndex = 4;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(160, 358);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(130, 38);
            btnInsert.TabIndex = 5;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(370, 358);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(130, 38);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(580, 358);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(130, 38);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvData
            // 
            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(15, 28);
            dgvData.MultiSelect = false;
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersVisible = false;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(810, 187);
            dgvData.TabIndex = 8;
            dgvData.CellClick += dgvData_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 658);
            Controls.Add(gbPerforma);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(gbKinerja);
            Controls.Add(gbDeveloper);
            Controls.Add(lblSubJudul);
            Controls.Add(lblJudul);
            Name = "Form1";
            Text = "Developer Team Performance Tracker";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Shown += Form1_Shown;
            gbDeveloper.ResumeLayout(false);
            gbDeveloper.PerformLayout();
            gbKinerja.ResumeLayout(false);
            gbKinerja.PerformLayout();
            gbPerforma.ResumeLayout(false);
            gbPerforma.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudFitur).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBug).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJudul;
        private Label lblSubJudul;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private GroupBox gbDeveloper;
        private GroupBox gbKinerja;
        private GroupBox gbPerforma;
        private TextBox txtNama;
        private ComboBox cmbProyek;
        private ComboBox cmbStatus;
        private NumericUpDown nudFitur;
        private NumericUpDown nudBug;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvData;
    }
}
