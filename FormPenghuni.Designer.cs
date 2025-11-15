namespace KamarKos
{
    partial class FormPenghuni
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
            txtIDPenghuni = new TextBox();
            lblNama = new Label();
            txtNamaPenghuni = new TextBox();
            lblNoHP = new Label();
            txtNoHP = new TextBox();
            txtAlamat = new TextBox();
            lblAlamat = new Label();
            lblKamar = new Label();
            cmbKamar = new ComboBox();
            dgvPenghuni = new DataGridView();
            btnTambah = new Button();
            btnEdit = new Button();
            btnHapus = new Button();
            btnBersih = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPenghuni).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(323, 29);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(161, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Data Penghuni Kos";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(65, 86);
            lblID.Name = "lblID";
            lblID.Size = new Size(108, 25);
            lblID.TabIndex = 1;
            lblID.Text = "ID Penghuni";
            // 
            // txtIDPenghuni
            // 
            txtIDPenghuni.Location = new Point(204, 86);
            txtIDPenghuni.Name = "txtIDPenghuni";
            txtIDPenghuni.Size = new Size(150, 31);
            txtIDPenghuni.TabIndex = 2;
            txtIDPenghuni.TextChanged += txtIDPenghuni_TextChanged;
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Location = new Point(65, 152);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(137, 25);
            lblNama.TabIndex = 3;
            lblNama.Text = "Nama Penghuni";
            // 
            // txtNamaPenghuni
            // 
            txtNamaPenghuni.Location = new Point(208, 152);
            txtNamaPenghuni.Name = "txtNamaPenghuni";
            txtNamaPenghuni.Size = new Size(150, 31);
            txtNamaPenghuni.TabIndex = 4;
            // 
            // lblNoHP
            // 
            lblNoHP.AutoSize = true;
            lblNoHP.Location = new Point(65, 212);
            lblNoHP.Name = "lblNoHP";
            lblNoHP.Size = new Size(97, 25);
            lblNoHP.TabIndex = 5;
            lblNoHP.Text = "Nomor HP";
            // 
            // txtNoHP
            // 
            txtNoHP.Location = new Point(208, 212);
            txtNoHP.Name = "txtNoHP";
            txtNoHP.Size = new Size(150, 31);
            txtNoHP.TabIndex = 6;
            // 
            // txtAlamat
            // 
            txtAlamat.Location = new Point(208, 270);
            txtAlamat.Name = "txtAlamat";
            txtAlamat.Size = new Size(150, 31);
            txtAlamat.TabIndex = 8;
            txtAlamat.TextChanged += txtAlamat_TextChanged;
            // 
            // lblAlamat
            // 
            lblAlamat.AutoSize = true;
            lblAlamat.Location = new Point(65, 270);
            lblAlamat.Name = "lblAlamat";
            lblAlamat.Size = new Size(68, 25);
            lblAlamat.TabIndex = 7;
            lblAlamat.Text = "Alamat";
            // 
            // lblKamar
            // 
            lblKamar.AutoSize = true;
            lblKamar.Location = new Point(65, 325);
            lblKamar.Name = "lblKamar";
            lblKamar.Size = new Size(108, 25);
            lblKamar.TabIndex = 9;
            lblKamar.Text = "Kode Kamar";
            lblKamar.Click += lblKamar_Click;
            // 
            // cmbKamar
            // 
            cmbKamar.FormattingEnabled = true;
            cmbKamar.Location = new Point(208, 325);
            cmbKamar.Name = "cmbKamar";
            cmbKamar.Size = new Size(182, 33);
            cmbKamar.TabIndex = 10;
            // 
            // dgvPenghuni
            // 
            dgvPenghuni.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPenghuni.Location = new Point(415, 96);
            dgvPenghuni.Name = "dgvPenghuni";
            dgvPenghuni.RowHeadersWidth = 62;
            dgvPenghuni.Size = new Size(360, 225);
            dgvPenghuni.TabIndex = 11;
            dgvPenghuni.CellContentClick += dgvPenghuni_CellContentClick;
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(72, 389);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(112, 34);
            btnTambah.TabIndex = 12;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(229, 389);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(112, 34);
            btnEdit.TabIndex = 13;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(386, 389);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(112, 34);
            btnHapus.TabIndex = 14;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = true;
            btnHapus.Click += btnHapus_Click;
            // 
            // btnBersih
            // 
            btnBersih.Location = new Point(545, 389);
            btnBersih.Name = "btnBersih";
            btnBersih.Size = new Size(112, 34);
            btnBersih.TabIndex = 15;
            btnBersih.Text = "Bersih";
            btnBersih.UseVisualStyleBackColor = true;
            btnBersih.Click += btnBersih_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(21, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 16;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // FormPenghuni
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnBersih);
            Controls.Add(btnHapus);
            Controls.Add(btnEdit);
            Controls.Add(btnTambah);
            Controls.Add(dgvPenghuni);
            Controls.Add(cmbKamar);
            Controls.Add(lblKamar);
            Controls.Add(txtAlamat);
            Controls.Add(lblAlamat);
            Controls.Add(txtNoHP);
            Controls.Add(lblNoHP);
            Controls.Add(txtNamaPenghuni);
            Controls.Add(lblNama);
            Controls.Add(txtIDPenghuni);
            Controls.Add(lblID);
            Controls.Add(lblTitle);
            Name = "FormPenghuni";
            Text = "FormPenghuni";
            Load += FormPenghuni_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvPenghuni).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblID;
        private TextBox txtIDPenghuni;
        private Label lblNama;
        private TextBox txtNamaPenghuni;
        private Label lblNoHP;
        private TextBox txtNoHP;
        private TextBox txtAlamat;
        private Label lblAlamat;
        private Label lblKamar;
        private ComboBox cmbKamar;
        private DataGridView dgvPenghuni;
        private Button btnTambah;
        private Button btnEdit;
        private Button btnHapus;
        private Button btnBersih;
        private Button btnBack;
    }
}