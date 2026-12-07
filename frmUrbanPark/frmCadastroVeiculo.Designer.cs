namespace frmUrbanPark
{
    partial class frmCadastroVeiculo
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
            btnCadastrar = new Button();
            btnLimpar = new Button();
            label3 = new Label();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            txtNomeCliente = new TextBox();
            label1 = new Label();
            label5 = new Label();
            txtModelo = new TextBox();
            txtCpf = new TextBox();
            label2 = new Label();
            panel2 = new Panel();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            label4 = new Label();
            txtPlaca = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.FromArgb(84, 33, 143);
            btnCadastrar.ForeColor = SystemColors.ButtonHighlight;
            btnCadastrar.Location = new Point(367, 256);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(133, 42);
            btnCadastrar.TabIndex = 28;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.FromArgb(17, 16, 25);
            btnLimpar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.ForeColor = Color.Cornsilk;
            btnLimpar.Location = new Point(519, 256);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(133, 42);
            btnLimpar.TabIndex = 29;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(34, 162);
            label3.Name = "label3";
            label3.Size = new Size(104, 50);
            label3.TabIndex = 5;
            label3.Text = "Cadastro\r\nde Veículo\r\n";
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(9, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(176, 322);
            panel1.TabIndex = 30;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.directions_car_80dp_E3E3E3_FILL0_wght400_GRAD0_opsz48;
            pictureBox1.Location = new Point(34, 79);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 80);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // txtNomeCliente
            // 
            txtNomeCliente.Location = new Point(232, 61);
            txtNomeCliente.Name = "txtNomeCliente";
            txtNomeCliente.ReadOnly = true;
            txtNomeCliente.Size = new Size(155, 23);
            txtNomeCliente.TabIndex = 20;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(32, 89);
            label1.Name = "label1";
            label1.Size = new Size(66, 20);
            label1.TabIndex = 19;
            label1.Text = "Modelo:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(32, 32);
            label5.Name = "label5";
            label5.Size = new Size(177, 20);
            label5.TabIndex = 25;
            label5.Text = "Cliente proprietário CPF:";
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(232, 90);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(155, 23);
            txtModelo.TabIndex = 22;
            // 
            // txtCpf
            // 
            txtCpf.Location = new Point(232, 32);
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(155, 23);
            txtCpf.TabIndex = 26;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(32, 117);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 21;
            label2.Text = "Placa:";
            // 
            // panel2
            // 
            panel2.Controls.Add(txtPlaca);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(txtCpf);
            panel2.Controls.Add(txtModelo);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(txtNomeCliente);
            panel2.Location = new Point(206, 21);
            panel2.Name = "panel2";
            panel2.Size = new Size(459, 169);
            panel2.TabIndex = 31;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(17, 16, 25);
            pictureBox2.Image = Properties.Resources.delete_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            pictureBox2.Location = new Point(528, 265);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(24, 24);
            pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox2.TabIndex = 32;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.FromArgb(84, 33, 143);
            pictureBox3.Image = Properties.Resources.save_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            pictureBox3.Location = new Point(379, 265);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(24, 24);
            pictureBox3.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox3.TabIndex = 33;
            pictureBox3.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(32, 60);
            label4.Name = "label4";
            label4.Size = new Size(126, 20);
            label4.TabIndex = 27;
            label4.Text = "Nome do cliente:";
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(232, 119);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(155, 23);
            txtPlaca.TabIndex = 28;
            // 
            // frmCadastroVeiculo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 16, 25);
            ClientSize = new Size(674, 320);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnCadastrar);
            Controls.Add(btnLimpar);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "frmCadastroVeiculo";
            Text = "frmCadastroVeiculo";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCadastrar;
        private Button btnLimpar;
        private Label label3;
        private Panel panel1;
        private PictureBox pictureBox1;
        private TextBox txtNomeCliente;
        private Label label1;
        private Label label5;
        private TextBox txtModelo;
        private TextBox txtCpf;
        private Label label2;
        private Panel panel2;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private TextBox txtPlaca;
        private Label label4;
    }
}