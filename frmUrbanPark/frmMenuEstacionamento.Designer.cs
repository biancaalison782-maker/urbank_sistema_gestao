namespace frmUrbanPark
{
    partial class frmMenuEstacionamento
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenuEstacionamento));
            label1 = new Label();
            label2 = new Label();
            btnCadastrarCliente = new Button();
            btnCadastrarVeiculo = new Button();
            btnSair = new Button();
            label3 = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            panel1 = new Panel();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(238, 35);
            label1.Name = "label1";
            label1.Size = new Size(116, 25);
            label1.TabIndex = 0;
            label1.Text = "Bem-vindo!";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(183, 122, 255);
            label2.Location = new Point(238, 60);
            label2.Name = "label2";
            label2.Size = new Size(240, 17);
            label2.TabIndex = 1;
            label2.Text = "Selecione uma opção no menu ao lado:";
            // 
            // btnCadastrarCliente
            // 
            btnCadastrarCliente.BackColor = Color.FromArgb(84, 33, 143);
            btnCadastrarCliente.ForeColor = SystemColors.ButtonHighlight;
            btnCadastrarCliente.Location = new Point(238, 104);
            btnCadastrarCliente.Name = "btnCadastrarCliente";
            btnCadastrarCliente.Size = new Size(180, 42);
            btnCadastrarCliente.TabIndex = 2;
            btnCadastrarCliente.Text = "Cadastro de Cliente";
            btnCadastrarCliente.UseVisualStyleBackColor = false;
          
            // 
            // btnCadastrarVeiculo
            // 
            btnCadastrarVeiculo.BackColor = Color.FromArgb(84, 33, 143);
            btnCadastrarVeiculo.ForeColor = SystemColors.ButtonHighlight;
            btnCadastrarVeiculo.Location = new Point(439, 104);
            btnCadastrarVeiculo.Name = "btnCadastrarVeiculo";
            btnCadastrarVeiculo.Size = new Size(189, 42);
            btnCadastrarVeiculo.TabIndex = 3;
            btnCadastrarVeiculo.Text = "Cadastro de Veículo";
            btnCadastrarVeiculo.UseVisualStyleBackColor = false;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.FromArgb(17, 16, 25);
            btnSair.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSair.ForeColor = Color.Cornsilk;
            btnSair.Location = new Point(379, 172);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(164, 42);
            btnSair.TabIndex = 4;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += button3_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(12, 145);
            label3.Name = "label3";
            label3.Size = new Size(153, 25);
            label3.TabIndex = 5;
            label3.Text = "Estacionamento";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(12, 170);
            label4.Name = "label4";
            label4.Size = new Size(143, 15);
            label4.TabIndex = 6;
            label4.Text = "Seu carro seguro, sempre!";
            label4.Click += label4_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.directions_car_80dp_E3E3E3_FILL0_wght400_GRAD0_opsz48;
            pictureBox1.Location = new Point(74, 60);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(78, 77);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.local_parking_80dp_E3E3E3_FILL0_wght400_GRAD0_opsz48;
            pictureBox2.Location = new Point(18, 81);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(56, 56);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(176, 322);
            panel1.TabIndex = 9;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.FromArgb(84, 33, 143);
            pictureBox3.Image = Properties.Resources.directions_car_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            pictureBox3.Location = new Point(453, 113);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(24, 24);
            pictureBox3.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox3.TabIndex = 10;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.FromArgb(84, 33, 143);
            pictureBox4.Image = Properties.Resources.person_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24_1_;
            pictureBox4.Location = new Point(248, 113);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(24, 24);
            pictureBox4.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox4.TabIndex = 11;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.FromArgb(17, 16, 25);
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(394, 181);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(24, 24);
            pictureBox5.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox5.TabIndex = 12;
            pictureBox5.TabStop = false;
            // 
            // frmMenuEstacionamento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 16, 25);
            ClientSize = new Size(674, 320);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(panel1);
            Controls.Add(btnSair);
            Controls.Add(btnCadastrarVeiculo);
            Controls.Add(btnCadastrarCliente);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmMenuEstacionamento";
            Text = "frmMenuEstacionamento";
            Load += frmMenuEstacionamento_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnCadastrarCliente;
        private Button btnCadastrarVeiculo;
        private Button btnSair;
        private Label label3;
        private Label label4;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Panel panel1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
    }
}