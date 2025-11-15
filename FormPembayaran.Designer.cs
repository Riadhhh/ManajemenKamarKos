namespace KamarKos
{
    partial class FormPembayaran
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
            lblTitle = new Label();
            lblID = new Label();
            txtIDPembayaran = new TextBox();
            lblNama = new Label();
            cmbPenghuni = new ComboBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            dgvPembayaran = new DataGridView();
            btnTambah = new Button();
            BtnEdit = new Button();
            btnHapus = new Button();
            btnBersih = new Button();
            label1 = new Label();
            cmbKamar = new ComboBox();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPembayaran).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(296, 37);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(190, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Form Pembayaran Kos";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(46, 96);
            lblID.Name = "lblID";
            lblID.Size = new Size(132, 25);
            lblID.TabIndex = 1;
            lblID.Text = "ID Pembayaran";
            // 
            // txtIDPembayaran
            // 
            txtIDPembayaran.Location = new Point(204, 93);
            txtIDPembayaran.Name = "txtIDPembayaran";
            txtIDPembayaran.Size = new Size(150, 31);
            txtIDPembayaran.TabIndex = 2;
            txtIDPembayaran.TextChanged += txtIDPembayaran_TextChanged;
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Location = new Point(46, 168);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(137, 25);
            lblNama.TabIndex = 3;
            lblNama.Text = "Nama Penghuni";
            // 
            // cmbPenghuni
            // 
            cmbPenghuni.FormattingEnabled = true;
            cmbPenghuni.Location = new Point(189, 168);
            cmbPenghuni.Name = "cmbPenghuni";
            cmbPenghuni.Size = new Size(182, 33);
            cmbPenghuni.TabIndex = 4;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(36, 276);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(162, 25);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Status Pembayaran";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "LUNAS", "BELUM LUNAS" });
            cmbStatus.Location = new Point(204, 276);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(182, 33);
            cmbStatus.TabIndex = 6;
            // 
            // dgvPembayaran
            // 
            dgvPembayaran.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPembayaran.Location = new Point(419, 65);
            dgvPembayaran.Name = "dgvPembayaran";
            dgvPembayaran.RowHeadersWidth = 62;
            dgvPembayaran.Size = new Size(360, 225);
            dgvPembayaran.TabIndex = 7;
            dgvPembayaran.CellContentClick += dgvPembayaran_CellContentClick;
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(92, 362);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(112, 34);
            btnTambah.TabIndex = 8;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += btnTambah_Click;
            // 
            // BtnEdit
            // 
            BtnEdit.Location = new Point(259, 362);
            BtnEdit.Name = "BtnEdit";
            BtnEdit.Size = new Size(112, 34);
            BtnEdit.TabIndex = 9;
            BtnEdit.Text = "Edit";
            BtnEdit.UseVisualStyleBackColor = true;
            BtnEdit.Click += BtnEdit_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(419, 362);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(112, 34);
            btnHapus.TabIndex = 10;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = true;
            btnHapus.Click += btnHapus_Click;
            // 
            // btnBersih
            // 
            btnBersih.Location = new Point(551, 347);
            btnBersih.Name = "btnBersih";
            btnBersih.Size = new Size(112, 34);
            btnBersih.TabIndex = 11;
            btnBersih.Text = "Bersih";
            btnBersih.UseVisualStyleBackColor = true;
            btnBersih.Click += btnBersih_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 227);
            label1.Name = "label1";
            label1.Size = new Size(114, 25);
            label1.TabIndex = 12;
            label1.Text = "Nama Kamar";
            // 
            // cmbKamar
            // 
            cmbKamar.FormattingEnabled = true;
            cmbKamar.Location = new Point(200, 231);
            cmbKamar.Name = "cmbKamar";
            cmbKamar.Size = new Size(182, 33);
            cmbKamar.TabIndex = 13;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(36, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 17;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // FormPembayaran
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(cmbKamar);
            Controls.Add(label1);
            Controls.Add(btnBersih);
            Controls.Add(btnHapus);
            Controls.Add(BtnEdit);
            Controls.Add(btnTambah);
            Controls.Add(dgvPembayaran);
            Controls.Add(cmbStatus);
            Controls.Add(lblStatus);
            Controls.Add(cmbPenghuni);
            Controls.Add(lblNama);
            Controls.Add(txtIDPembayaran);
            Controls.Add(lblID);
            Controls.Add(lblTitle);
            Name = "FormPembayaran";
            Text = "FormPembayaran";
            Load += FormPembayaran_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPembayaran).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblID;
        private TextBox txtIDPembayaran;
        private Label lblNama;
        private ComboBox cmbPenghuni;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private DataGridView dgvPembayaran;
        private Button btnTambah;
        private Button BtnEdit;
        private Button btnHapus;
        private Button btnBersih;
        private Label label1;
        private ComboBox cmbKamar;
        private Button btnBack;
    }
}