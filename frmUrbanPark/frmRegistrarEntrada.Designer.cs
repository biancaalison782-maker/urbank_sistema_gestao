namespace frmUrbanPark
{
    partial class frmRegistrarEntrada : Form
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
            btnCancelar = new Button();
            btnRegistrarEntrada = new Button();
            grpMovimentacao = new GroupBox();
            dtInfoHrEntrada = new DateTimePicker();
            dtInfoDtEntrada = new DateTimePicker();
            txtVagaSelecionada = new TextBox();
            lblHoraEntrada = new Label();
            lblDataEntrada = new Label();
            lblVagaSelecionada = new Label();
            grpDadosVeiculo = new GroupBox();
            txtCorModelo = new TextBox();
            txtPlacaCliente = new TextBox();
            txtNomeCliente = new TextBox();
            lblCorModelo = new Label();
            lblPlaca = new Label();
            lblCliente = new Label();
            grpBuscarVeiculo = new GroupBox();
            btnBuscarPorPlaca = new Button();
            mskPlacaveiculo = new MaskedTextBox();
            lblPlacaVeiculo = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            panel1.SuspendLayout();
            grpMovimentacao.SuspendLayout();
            grpDadosVeiculo.SuspendLayout();
            grpBuscarVeiculo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnCancelar);
            panel1.Controls.Add(btnRegistrarEntrada);
            panel1.Location = new Point(4, 380);
            panel1.Name = "panel1";
            panel1.Size = new Size(806, 73);
            panel1.TabIndex = 11;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(255, 192, 192);
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(626, 18);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(146, 39);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnRegistrarEntrada
            // 
            btnRegistrarEntrada.BackColor = Color.FromArgb(192, 255, 192);
            btnRegistrarEntrada.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarEntrada.Location = new Point(455, 18);
            btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            btnRegistrarEntrada.Size = new Size(146, 39);
            btnRegistrarEntrada.TabIndex = 0;
            btnRegistrarEntrada.Text = "Registrar Entrada";
            btnRegistrarEntrada.UseVisualStyleBackColor = false;
            // 
            // grpMovimentacao
            // 
            grpMovimentacao.Controls.Add(dtInfoHrEntrada);
            grpMovimentacao.Controls.Add(dtInfoDtEntrada);
            grpMovimentacao.Controls.Add(txtVagaSelecionada);
            grpMovimentacao.Controls.Add(lblHoraEntrada);
            grpMovimentacao.Controls.Add(lblDataEntrada);
            grpMovimentacao.Controls.Add(lblVagaSelecionada);
            grpMovimentacao.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpMovimentacao.ForeColor = Color.FromArgb(135, 61, 224);
            grpMovimentacao.Location = new Point(407, 209);
            grpMovimentacao.Name = "grpMovimentacao";
            grpMovimentacao.Size = new Size(389, 153);
            grpMovimentacao.TabIndex = 10;
            grpMovimentacao.TabStop = false;
            grpMovimentacao.Text = "Movimentação";
            // 
            // dtInfoHrEntrada
            // 
            dtInfoHrEntrada.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoHrEntrada.CustomFormat = "HH:mm";
            dtInfoHrEntrada.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoHrEntrada.Format = DateTimePickerFormat.Custom;
            dtInfoHrEntrada.Location = new Point(176, 107);
            dtInfoHrEntrada.Name = "dtInfoHrEntrada";
            dtInfoHrEntrada.ShowUpDown = true;
            dtInfoHrEntrada.Size = new Size(175, 29);
            dtInfoHrEntrada.TabIndex = 8;
            dtInfoHrEntrada.Value = new DateTime(2026, 11, 26, 11, 1, 30, 0);
            // 
            // dtInfoDtEntrada
            // 
            dtInfoDtEntrada.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoDtEntrada.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoDtEntrada.Format = DateTimePickerFormat.Short;
            dtInfoDtEntrada.ImeMode = ImeMode.NoControl;
            dtInfoDtEntrada.Location = new Point(176, 72);
            dtInfoDtEntrada.Name = "dtInfoDtEntrada";
            dtInfoDtEntrada.Size = new Size(175, 29);
            dtInfoDtEntrada.TabIndex = 7;
            // 
            // txtVagaSelecionada
            // 
            txtVagaSelecionada.Location = new Point(176, 43);
            txtVagaSelecionada.Multiline = true;
            txtVagaSelecionada.Name = "txtVagaSelecionada";
            txtVagaSelecionada.Size = new Size(175, 23);
            txtVagaSelecionada.TabIndex = 6;
            // 
            // lblHoraEntrada
            // 
            lblHoraEntrada.AutoSize = true;
            lblHoraEntrada.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHoraEntrada.ForeColor = SystemColors.ControlLightLight;
            lblHoraEntrada.Location = new Point(22, 105);
            lblHoraEntrada.Name = "lblHoraEntrada";
            lblHoraEntrada.Size = new Size(144, 21);
            lblHoraEntrada.TabIndex = 4;
            lblHoraEntrada.Text = "Horario de Entrada:";
            // 
            // lblDataEntrada
            // 
            lblDataEntrada.AutoSize = true;
            lblDataEntrada.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDataEntrada.ForeColor = SystemColors.ControlLightLight;
            lblDataEntrada.Location = new Point(22, 74);
            lblDataEntrada.Name = "lblDataEntrada";
            lblDataEntrada.Size = new Size(123, 21);
            lblDataEntrada.TabIndex = 3;
            lblDataEntrada.Text = "Data de Entrada:";
            // 
            // lblVagaSelecionada
            // 
            lblVagaSelecionada.AutoSize = true;
            lblVagaSelecionada.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVagaSelecionada.ForeColor = SystemColors.ControlLightLight;
            lblVagaSelecionada.Location = new Point(22, 43);
            lblVagaSelecionada.Name = "lblVagaSelecionada";
            lblVagaSelecionada.Size = new Size(134, 21);
            lblVagaSelecionada.TabIndex = 2;
            lblVagaSelecionada.Text = "Vaga Selecionada:";
            // 
            // grpDadosVeiculo
            // 
            grpDadosVeiculo.Controls.Add(txtCorModelo);
            grpDadosVeiculo.Controls.Add(txtPlacaCliente);
            grpDadosVeiculo.Controls.Add(txtNomeCliente);
            grpDadosVeiculo.Controls.Add(lblCorModelo);
            grpDadosVeiculo.Controls.Add(lblPlaca);
            grpDadosVeiculo.Controls.Add(lblCliente);
            grpDadosVeiculo.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDadosVeiculo.ForeColor = Color.FromArgb(135, 61, 224);
            grpDadosVeiculo.Location = new Point(20, 209);
            grpDadosVeiculo.Name = "grpDadosVeiculo";
            grpDadosVeiculo.Size = new Size(381, 153);
            grpDadosVeiculo.TabIndex = 9;
            grpDadosVeiculo.TabStop = false;
            grpDadosVeiculo.Text = "Dados Do Veículo";
            // 
            // txtCorModelo
            // 
            txtCorModelo.Location = new Point(133, 106);
            txtCorModelo.Multiline = true;
            txtCorModelo.Name = "txtCorModelo";
            txtCorModelo.Size = new Size(175, 23);
            txtCorModelo.TabIndex = 6;
            // 
            // txtPlacaCliente
            // 
            txtPlacaCliente.Location = new Point(133, 77);
            txtPlacaCliente.Multiline = true;
            txtPlacaCliente.Name = "txtPlacaCliente";
            txtPlacaCliente.Size = new Size(175, 23);
            txtPlacaCliente.TabIndex = 5;
            // 
            // txtNomeCliente
            // 
            txtNomeCliente.Location = new Point(133, 43);
            txtNomeCliente.Multiline = true;
            txtNomeCliente.Name = "txtNomeCliente";
            txtNomeCliente.Size = new Size(175, 23);
            txtNomeCliente.TabIndex = 4;
            // 
            // lblCorModelo
            // 
            lblCorModelo.AutoSize = true;
            lblCorModelo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCorModelo.ForeColor = SystemColors.ControlLightLight;
            lblCorModelo.Location = new Point(22, 106);
            lblCorModelo.Name = "lblCorModelo";
            lblCorModelo.Size = new Size(105, 21);
            lblCorModelo.TabIndex = 3;
            lblCorModelo.Text = "Cor / Modelo:";
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPlaca.ForeColor = SystemColors.ControlLightLight;
            lblPlaca.Location = new Point(22, 74);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(49, 21);
            lblPlaca.TabIndex = 2;
            lblPlaca.Text = "Placa:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCliente.ForeColor = SystemColors.ControlLightLight;
            lblCliente.Location = new Point(22, 43);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(61, 21);
            lblCliente.TabIndex = 1;
            lblCliente.Text = "Cliente:";
            // 
            // grpBuscarVeiculo
            // 
            grpBuscarVeiculo.Controls.Add(btnBuscarPorPlaca);
            grpBuscarVeiculo.Controls.Add(mskPlacaveiculo);
            grpBuscarVeiculo.Controls.Add(lblPlacaVeiculo);
            grpBuscarVeiculo.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpBuscarVeiculo.ForeColor = Color.FromArgb(135, 61, 224);
            grpBuscarVeiculo.Location = new Point(20, 112);
            grpBuscarVeiculo.Name = "grpBuscarVeiculo";
            grpBuscarVeiculo.Size = new Size(776, 88);
            grpBuscarVeiculo.TabIndex = 8;
            grpBuscarVeiculo.TabStop = false;
            grpBuscarVeiculo.Text = "Buscar Veículo";
            // 
            // btnBuscarPorPlaca
            // 
            btnBuscarPorPlaca.BackColor = SystemColors.ButtonFace;
            btnBuscarPorPlaca.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBuscarPorPlaca.ForeColor = SystemColors.Desktop;
            btnBuscarPorPlaca.Location = new Point(329, 32);
            btnBuscarPorPlaca.Name = "btnBuscarPorPlaca";
            btnBuscarPorPlaca.Size = new Size(138, 36);
            btnBuscarPorPlaca.TabIndex = 2;
            btnBuscarPorPlaca.Text = "buscar por placa";
            btnBuscarPorPlaca.UseVisualStyleBackColor = false;
            // 
            // mskPlacaveiculo
            // 
            mskPlacaveiculo.Location = new Point(169, 35);
            mskPlacaveiculo.Name = "mskPlacaveiculo";
            mskPlacaveiculo.Size = new Size(139, 33);
            mskPlacaveiculo.TabIndex = 1;
            // 
            // lblPlacaVeiculo
            // 
            lblPlacaVeiculo.AutoSize = true;
            lblPlacaVeiculo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPlacaVeiculo.ForeColor = SystemColors.ControlLightLight;
            lblPlacaVeiculo.Location = new Point(22, 41);
            lblPlacaVeiculo.Name = "lblPlacaVeiculo";
            lblPlacaVeiculo.Size = new Size(124, 21);
            lblPlacaVeiculo.TabIndex = 0;
            lblPlacaVeiculo.Text = "Placa de Veículo:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(125, 185);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 7;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.directions_car_80dp_E3E3E3_FILL0_wght400_GRAD0_opsz48;
            pictureBox1.Location = new Point(44, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 80);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(-2, -1);
            panel2.Name = "panel2";
            panel2.Size = new Size(812, 107);
            panel2.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(191, 33);
            label2.Name = "label2";
            label2.Size = new Size(163, 40);
            label2.TabIndex = 13;
            label2.Text = "UrbanPark";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(446, 20);
            label3.Name = "label3";
            label3.Size = new Size(212, 32);
            label3.TabIndex = 14;
            label3.Text = "Registrar Entrada";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(410, 52);
            label4.Name = "label4";
            label4.Size = new Size(383, 21);
            label4.TabIndex = 15;
            label4.Text = "Inicia a movimentação do veículo no estacionamento. ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(143, 0);
            label5.Name = "label5";
            label5.Size = new Size(52, 86);
            label5.TabIndex = 16;
            label5.Text = "|";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(360, 0);
            label6.Name = "label6";
            label6.Size = new Size(52, 86);
            label6.TabIndex = 17;
            label6.Text = "|";
            // 
            // frmRegistrarEntrada
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 16, 25);
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(grpMovimentacao);
            Controls.Add(grpDadosVeiculo);
            Controls.Add(grpBuscarVeiculo);
            Controls.Add(label1);
            Name = "frmRegistrarEntrada";
            Text = "frmRegistrarEntrada";
            Load += frmRegistrarEntrada_Load;
            panel1.ResumeLayout(false);
            grpMovimentacao.ResumeLayout(false);
            grpMovimentacao.PerformLayout();
            grpDadosVeiculo.ResumeLayout(false);
            grpDadosVeiculo.PerformLayout();
            grpBuscarVeiculo.ResumeLayout(false);
            grpBuscarVeiculo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btnCancelar;
        private Button btnRegistrarEntrada;
        private GroupBox grpMovimentacao;
        private DateTimePicker dtInfoHrEntrada;
        private DateTimePicker dtInfoDtEntrada;
        private TextBox txtVagaSelecionada;
        private Label lblHoraEntrada;
        private Label lblDataEntrada;
        private Label lblVagaSelecionada;
        private GroupBox grpDadosVeiculo;
        private TextBox txtCorModelo;
        private TextBox txtPlacaCliente;
        private TextBox txtNomeCliente;
        private Label lblCorModelo;
        private Label lblPlaca;
        private Label lblCliente;
        private GroupBox grpBuscarVeiculo;
        private Button btnBuscarPorPlaca;
        private MaskedTextBox mskPlacaveiculo;
        private Label lblPlacaVeiculo;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label5;
        private Label label6;
    }
}