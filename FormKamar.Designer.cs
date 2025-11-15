namespace KamarKos
{
    partial class FormKamar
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
            label1 = new Label();
            lblKode = new Label();
            txtKodeKamar = new TextBox();
            lblNama = new Label();
            txtNamaKamar = new TextBox();
            lblHarga = new Label();
            txtHarga = new TextBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            dgvKamar = new DataGridView();
            btnTambah = new Button();
            btnEdit = new Button();
            btnHapus = new Button();
            btnBersih = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKamar).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(338, 24);
            label1.Name = "label1";
            label1.Size = new Size(151, 25);
            label1.TabIndex = 0;
            label1.Text = "Form Data Kamar";
            // 
            // lblKode
            // 
            lblKode.AutoSize = true;
            lblKode.Location = new Point(65, 108);
            lblKode.Name = "lblKode";
            lblKode.Size = new Size(108, 25);
            lblKode.TabIndex = 1;
            lblKode.Text = "Kode Kamar";
            // 
            // txtKodeKamar
            // 
            txtKodeKamar.Location = new Point(191, 108);
            txtKodeKamar.Name = "txtKodeKamar";
            txtKodeKamar.Size = new Size(150, 31);
            txtKodeKamar.TabIndex = 2;
            txtKodeKamar.TextChanged += txtKodeKamar_TextChanged;
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Location = new Point(65, 165);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(114, 25);
            lblNama.TabIndex = 3;
            lblNama.Text = "Nama Kamar";
            // 
            // txtNamaKamar
            // 
            txtNamaKamar.Location = new Point(191, 162);
            txtNamaKamar.Name = "txtNamaKamar";
            txtNamaKamar.Size = new Size(150, 31);
            txtNamaKamar.TabIndex = 4;
            // 
            // lblHarga
            // 
            lblHarga.AutoSize = true;
            lblHarga.Location = new Point(65, 227);
            lblHarga.Name = "lblHarga";
            lblHarga.Size = new Size(60, 25);
            lblHarga.TabIndex = 5;
            lblHarga.Text = "Harga";
            // 
            // txtHarga
            // 
            txtHarga.Location = new Point(191, 227);
            txtHarga.Name = "txtHarga";
            txtHarga.Size = new Size(150, 31);
            txtHarga.TabIndex = 6;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(65, 290);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 25);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Status";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Kosong", "Terisi" });
            cmbStatus.Location = new Point(172, 290);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(182, 33);
            cmbStatus.TabIndex = 8;
            // 
            // dgvKamar
            // 
            dgvKamar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKamar.Location = new Point(392, 98);
            dgvKamar.Name = "dgvKamar";
            dgvKamar.RowHeadersWidth = 62;
            dgvKamar.Size = new Size(360, 225);
            dgvKamar.TabIndex = 9;
            dgvKamar.CellContentClick += dgvKamar_CellContentClick;
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(91, 379);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(112, 34);
            btnTambah.TabIndex = 10;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(229, 379);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(112, 34);
            btnEdit.TabIndex = 11;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(377, 379);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(112, 34);
            btnHapus.TabIndex = 12;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = true;
            btnHapus.Click += btnHapus_Click;
            // 
            // btnBersih
            // 
            btnBersih.Location = new Point(528, 379);
            btnBersih.Name = "btnBersih";
            btnBersih.Size = new Size(112, 34);
            btnBersih.TabIndex = 13;
            btnBersih.Text = "Bersih";
            btnBersih.UseVisualStyleBackColor = true;
            btnBersih.Click += btnBersih_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(27, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 17;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // FormKamar
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnBersih);
            Controls.Add(btnHapus);
            Controls.Add(btnEdit);
            Controls.Add(btnTambah);
            Controls.Add(dgvKamar);
            Controls.Add(cmbStatus);
            Controls.Add(lblStatus);
            Controls.Add(txtHarga);
            Controls.Add(lblHarga);
            Controls.Add(txtNamaKamar);
            Controls.Add(lblNama);
            Controls.Add(txtKodeKamar);
            Controls.Add(lblKode);
            Controls.Add(label1);
            Name = "FormKamar";
            Text = "FormKamar";
            Load += FormKamar_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvKamar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblKode;
        private TextBox txtKodeKamar;
        private Label lblNama;
        private TextBox txtNamaKamar;
        private Label lblHarga;
        private TextBox txtHarga;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private DataGridView dgvKamar;
        private Button btnTambah;
        private Button btnEdit;
        private Button btnHapus;
        private Button btnBersih;
        private Button btnBack;
    }
}