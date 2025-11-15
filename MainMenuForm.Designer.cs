namespace KamarKos
{
    partial class MainMenuForm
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
            btnKamar = new Button();
            btnPenghuni = new Button();
            btnPembayaran = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // btnKamar
            // 
            btnKamar.Location = new Point(101, 113);
            btnKamar.Name = "btnKamar";
            btnKamar.Size = new Size(112, 34);
            btnKamar.TabIndex = 0;
            btnKamar.Text = "Kamar";
            btnKamar.UseVisualStyleBackColor = true;
            btnKamar.Click += btnKamar_Click;
            // 
            // btnPenghuni
            // 
            btnPenghuni.Location = new Point(101, 172);
            btnPenghuni.Name = "btnPenghuni";
            btnPenghuni.Size = new Size(112, 34);
            btnPenghuni.TabIndex = 1;
            btnPenghuni.Text = "Penghuni";
            btnPenghuni.UseVisualStyleBackColor = true;
            btnPenghuni.Click += btnPenghuni_Click;
            // 
            // btnPembayaran
            // 
            btnPembayaran.Location = new Point(101, 233);
            btnPembayaran.Name = "btnPembayaran";
            btnPembayaran.Size = new Size(170, 34);
            btnPembayaran.TabIndex = 2;
            btnPembayaran.Text = "Pembayaran";
            btnPembayaran.UseVisualStyleBackColor = true;
            btnPembayaran.Click += btnPembayaran_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(101, 292);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(112, 34);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogout);
            Controls.Add(btnPembayaran);
            Controls.Add(btnPenghuni);
            Controls.Add(btnKamar);
            Name = "MainMenuForm";
            Text = "MainMenuForm";
            Load += MainMenuForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnKamar;
        private Button btnPenghuni;
        private Button btnPembayaran;
        private Button btnLogout;
    }
}