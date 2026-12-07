namespace frmUrbanPark
{
    partial class frmCadastroCliente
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
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            btnLimpar = new Button();
            btnCadastrar = new Button();
            label1 = new Label();
            txtNome = new TextBox();
            label2 = new Label();
            txtTelefone = new TextBox();
            label4 = new Label();
            txtEmail = new TextBox();
            label5 = new Label();
            txtCpf = new TextBox();
            panel2 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(6, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(176, 322);
            panel1.TabIndex = 18;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.person_80dp_E3E3E3_FILL0_wght400_GRAD0_opsz48;
            pictureBox1.Location = new Point(40, 79);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 80);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 22;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(34, 162);
            label3.Name = "label3";
            label3.Size = new Size(100, 50);
            label3.TabIndex = 5;
            label3.Text = "Cadastro\r\nde Cliente\r\n";
            label3.Click += label3_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.FromArgb(17, 16, 25);
            btnLimpar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.ForeColor = Color.Cornsilk;
            btnLimpar.Location = new Point(376, 256);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(125, 42);
            btnLimpar.TabIndex = 17;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.FromArgb(84, 33, 143);
            btnCadastrar.Location = new Point(524, 256);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(125, 42);
            btnCadastrar.TabIndex = 15;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(16, 80);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 19;
            label1.Text = "Nome Completo:";
            label1.Click += label1_Click;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(16, 98);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(158, 23);
            txtNome.TabIndex = 20;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(15, 11);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 21;
            label2.Text = "Telefone";
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(15, 29);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(159, 23);
            txtTelefone.TabIndex = 22;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(199, 80);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 23;
            label4.Text = "email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(199, 98);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(158, 23);
            txtEmail.TabIndex = 24;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(199, 11);
            label5.Name = "label5";
            label5.Size = new Size(29, 15);
            label5.TabIndex = 25;
            label5.Text = "Cpf:";
            // 
            // txtCpf
            // 
            txtCpf.Location = new Point(199, 29);
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(158, 23);
            txtCpf.TabIndex = 26;
            // 
            // panel2
            // 
            panel2.Controls.Add(label2);
            panel2.Controls.Add(txtEmail);
            panel2.Controls.Add(txtCpf);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txtTelefone);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(txtNome);
            panel2.Location = new Point(203, 21);
            panel2.Name = "panel2";
            panel2.Size = new Size(459, 169);
            panel2.TabIndex = 27;
            // 
            // frmCadastroCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 16, 25);
            ClientSize = new Size(674, 320);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnCadastrar);
            Controls.Add(btnLimpar);
            Name = "frmCadastroCliente";
            Text = "frmCadastroCliente";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Label label3;
        private Button btnLimpar;
        private Button btnCadastrar;
        private PictureBox pictureBox1;
        private Label label1;
        private Panel panel2;
        private TextBox txtNome;
        private Label label2;
        private TextBox txtTelefone;
        private Label label4;
        private TextBox txtEmail;
        private Label label5;
        private TextBox txtCpf;
    }
}