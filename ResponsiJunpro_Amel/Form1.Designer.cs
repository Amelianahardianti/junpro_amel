namespace ResponsiJunpro_Amel
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Logo = new System.Windows.Forms.Label();
            this.txtnama_dev = new System.Windows.Forms.TextBox();
            this.txtfitur_selesai = new System.Windows.Forms.TextBox();
            this.txtjumlah_bug = new System.Windows.Forms.TextBox();
            this.cmbnama_proyek = new System.Windows.Forms.ComboBox();
            this.cmbstatus_kontrak = new System.Windows.Forms.ComboBox();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtid_dev = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // Logo
            // 
            this.Logo.AutoSize = true;
            this.Logo.Location = new System.Drawing.Point(353, 28);
            this.Logo.Name = "Logo";
            this.Logo.Size = new System.Drawing.Size(78, 13);
            this.Logo.TabIndex = 0;
            this.Logo.Text = "Aplikasi Junrpo";
            this.Logo.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtnama_dev
            // 
            this.txtnama_dev.Location = new System.Drawing.Point(128, 73);
            this.txtnama_dev.Name = "txtnama_dev";
            this.txtnama_dev.Size = new System.Drawing.Size(272, 20);
            this.txtnama_dev.TabIndex = 1;
            // 
            // txtfitur_selesai
            // 
            this.txtfitur_selesai.Location = new System.Drawing.Point(115, 234);
            this.txtfitur_selesai.Name = "txtfitur_selesai";
            this.txtfitur_selesai.Size = new System.Drawing.Size(135, 20);
            this.txtfitur_selesai.TabIndex = 2;
            this.txtfitur_selesai.TextChanged += new System.EventHandler(this.txtfitur_selesai_TextChanged);
            // 
            // txtjumlah_bug
            // 
            this.txtjumlah_bug.Location = new System.Drawing.Point(115, 260);
            this.txtjumlah_bug.Name = "txtjumlah_bug";
            this.txtjumlah_bug.Size = new System.Drawing.Size(135, 20);
            this.txtjumlah_bug.TabIndex = 3;
            this.txtjumlah_bug.TextChanged += new System.EventHandler(this.txtjumlah_bug_TextChanged);
            // 
            // cmbnama_proyek
            // 
            this.cmbnama_proyek.FormattingEnabled = true;
            this.cmbnama_proyek.Location = new System.Drawing.Point(128, 107);
            this.cmbnama_proyek.Name = "cmbnama_proyek";
            this.cmbnama_proyek.Size = new System.Drawing.Size(272, 21);
            this.cmbnama_proyek.TabIndex = 4;
            this.cmbnama_proyek.SelectedIndexChanged += new System.EventHandler(this.cmbnama_proyek_SelectedIndexChanged);
            // 
            // cmbstatus_kontrak
            // 
            this.cmbstatus_kontrak.FormattingEnabled = true;
            this.cmbstatus_kontrak.Location = new System.Drawing.Point(128, 144);
            this.cmbstatus_kontrak.Name = "cmbstatus_kontrak";
            this.cmbstatus_kontrak.Size = new System.Drawing.Size(272, 21);
            this.cmbstatus_kontrak.TabIndex = 5;
            this.cmbstatus_kontrak.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // btnInsert
            // 
            this.btnInsert.Location = new System.Drawing.Point(115, 309);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(121, 36);
            this.btnInsert.TabIndex = 6;
            this.btnInsert.Text = "btnInsert";
            this.btnInsert.UseVisualStyleBackColor = true;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(320, 307);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(111, 41);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "btnUpdate";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(555, 309);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 40);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "btnDelete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(115, 370);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(582, 150);
            this.dataGridView1.TabIndex = 9;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "Nama Developer";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Pilih Proyek";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 147);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 13);
            this.label3.TabIndex = 12;
            this.label3.Text = "STatus kontrak";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 234);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 13);
            this.label4.TabIndex = 13;
            this.label4.Text = "Fitur SELESAI ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 267);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Jumlah Bug";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(317, 234);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 13);
            this.label6.TabIndex = 15;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(317, 267);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 13);
            this.label7.TabIndex = 16;
            // 
            // txtid_dev
            // 
            this.txtid_dev.Location = new System.Drawing.Point(115, 527);
            this.txtid_dev.Name = "txtid_dev";
            this.txtid_dev.Size = new System.Drawing.Size(100, 20);
            this.txtid_dev.TabIndex = 17;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 559);
            this.Controls.Add(this.txtid_dev);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.cmbstatus_kontrak);
            this.Controls.Add(this.cmbnama_proyek);
            this.Controls.Add(this.txtjumlah_bug);
            this.Controls.Add(this.txtfitur_selesai);
            this.Controls.Add(this.txtnama_dev);
            this.Controls.Add(this.Logo);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Logo;
        private System.Windows.Forms.TextBox txtnama_dev;
        private System.Windows.Forms.TextBox txtfitur_selesai;
        private System.Windows.Forms.TextBox txtjumlah_bug;
        private System.Windows.Forms.ComboBox cmbnama_proyek;
        private System.Windows.Forms.ComboBox cmbstatus_kontrak;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtid_dev;
    }
}

