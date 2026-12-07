namespace frmUrbanPark
{
    partial class frmRegistrarSaida : Form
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
            grpBuscarVeiculo = new GroupBox();
            btnBuscarPorPlaca = new Button();
            mskPlacaveiculo = new MaskedTextBox();
            lblPlacaVeiculo = new Label();
            grpDadosVeiculo = new GroupBox();
            txtNumeroVaga = new TextBox();
            lblNumeroVaga = new Label();
            txtCorModelo = new TextBox();
            txtPlacaCliente = new TextBox();
            txtNomeCliente = new TextBox();
            lblCorModelo = new Label();
            lblPlaca = new Label();
            lblCliente = new Label();
            grpMovimentacao = new GroupBox();
            dtInfoHrSaida = new DateTimePicker();
            dtInfoDtSaida = new DateTimePicker();
            txtDtHoraEntrada = new TextBox();
            lblHoraEntrada = new Label();
            lblDataEntrada = new Label();
            lblDataHoraEntrada = new Label();
            btnRegistrarEntrada = new Button();
            btnCancelar = new Button();
            grpCalculo = new GroupBox();
            panel1 = new Panel();
            lblValorAPagar = new Label();
            txtValorAPagar = new Label();
            txtInfoTarifa = new TextBox();
            txtInfoTempoPermanencia = new TextBox();
            lblTarifaVigente = new Label();
            lblTempoPermanencia = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            label7 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            grpBuscarVeiculo.SuspendLayout();
            grpDadosVeiculo.SuspendLayout();
            grpMovimentacao.SuspendLayout();
            grpCalculo.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(118, 186);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 1;
            label1.Click += label1_Click;
            // 
            // grpBuscarVeiculo
            // 
            grpBuscarVeiculo.Controls.Add(mskPlacaveiculo);
            grpBuscarVeiculo.Controls.Add(btnBuscarPorPlaca);
            grpBuscarVeiculo.Controls.Add(lblPlacaVeiculo);
            grpBuscarVeiculo.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpBuscarVeiculo.ForeColor = Color.FromArgb(135, 61, 224);
            grpBuscarVeiculo.Location = new Point(13, 95);
            grpBuscarVeiculo.Name = "grpBuscarVeiculo";
            grpBuscarVeiculo.Size = new Size(776, 88);
            grpBuscarVeiculo.TabIndex = 2;
            grpBuscarVeiculo.TabStop = false;
            grpBuscarVeiculo.Text = "Buscar Veículo";
            // 
            // btnBuscarPorPlaca
            // 
            btnBuscarPorPlaca.BackColor = SystemColors.ButtonFace;
            btnBuscarPorPlaca.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBuscarPorPlaca.ForeColor = SystemColors.Desktop;
            btnBuscarPorPlaca.Location = new Point(326, 37);
            btnBuscarPorPlaca.Name = "btnBuscarPorPlaca";
            btnBuscarPorPlaca.Size = new Size(138, 36);
            btnBuscarPorPlaca.TabIndex = 2;
            btnBuscarPorPlaca.Text = "buscar por placa";
            btnBuscarPorPlaca.UseVisualStyleBackColor = false;
            btnBuscarPorPlaca.Click += button1_Click;
            // 
            // mskPlacaveiculo
            // 
            mskPlacaveiculo.Location = new Point(169, 39);
            mskPlacaveiculo.Name = "mskPlacaveiculo";
            mskPlacaveiculo.Size = new Size(139, 33);
            mskPlacaveiculo.TabIndex = 1;
            // 
            // lblPlacaVeiculo
            // 
            lblPlacaVeiculo.AutoSize = true;
            lblPlacaVeiculo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPlacaVeiculo.ForeColor = SystemColors.Control;
            lblPlacaVeiculo.Location = new Point(22, 43);
            lblPlacaVeiculo.Name = "lblPlacaVeiculo";
            lblPlacaVeiculo.Size = new Size(124, 21);
            lblPlacaVeiculo.TabIndex = 0;
            lblPlacaVeiculo.Text = "Placa de Veículo:";
            lblPlacaVeiculo.Click += lblPlacaVeiculo_Click;
            // 
            // grpDadosVeiculo
            // 
            grpDadosVeiculo.Controls.Add(txtNumeroVaga);
            grpDadosVeiculo.Controls.Add(lblNumeroVaga);
            grpDadosVeiculo.Controls.Add(txtCorModelo);
            grpDadosVeiculo.Controls.Add(txtPlacaCliente);
            grpDadosVeiculo.Controls.Add(txtNomeCliente);
            grpDadosVeiculo.Controls.Add(lblCorModelo);
            grpDadosVeiculo.Controls.Add(lblPlaca);
            grpDadosVeiculo.Controls.Add(lblCliente);
            grpDadosVeiculo.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDadosVeiculo.ForeColor = Color.FromArgb(135, 61, 224);
            grpDadosVeiculo.Location = new Point(13, 186);
            grpDadosVeiculo.Name = "grpDadosVeiculo";
            grpDadosVeiculo.Size = new Size(327, 192);
            grpDadosVeiculo.TabIndex = 3;
            grpDadosVeiculo.TabStop = false;
            grpDadosVeiculo.Text = "Dados Do Veículo";
            // 
            // txtNumeroVaga
            // 
            txtNumeroVaga.Location = new Point(133, 155);
            txtNumeroVaga.Multiline = true;
            txtNumeroVaga.Name = "txtNumeroVaga";
            txtNumeroVaga.Size = new Size(175, 23);
            txtNumeroVaga.TabIndex = 8;
            // 
            // lblNumeroVaga
            // 
            lblNumeroVaga.AutoSize = true;
            lblNumeroVaga.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNumeroVaga.ForeColor = SystemColors.Control;
            lblNumeroVaga.Location = new Point(25, 157);
            lblNumeroVaga.Name = "lblNumeroVaga";
            lblNumeroVaga.Size = new Size(47, 21);
            lblNumeroVaga.TabIndex = 7;
            lblNumeroVaga.Text = "Vaga:";
            // 
            // txtCorModelo
            // 
            txtCorModelo.Location = new Point(133, 117);
            txtCorModelo.Multiline = true;
            txtCorModelo.Name = "txtCorModelo";
            txtCorModelo.Size = new Size(175, 23);
            txtCorModelo.TabIndex = 6;
            // 
            // txtPlacaCliente
            // 
            txtPlacaCliente.Location = new Point(133, 79);
            txtPlacaCliente.Multiline = true;
            txtPlacaCliente.Name = "txtPlacaCliente";
            txtPlacaCliente.Size = new Size(175, 23);
            txtPlacaCliente.TabIndex = 5;
            txtPlacaCliente.TextChanged += txtPlacaCliente_TextChanged;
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
            lblCorModelo.ForeColor = SystemColors.Control;
            lblCorModelo.Location = new Point(22, 117);
            lblCorModelo.Name = "lblCorModelo";
            lblCorModelo.Size = new Size(105, 21);
            lblCorModelo.TabIndex = 3;
            lblCorModelo.Text = "Cor / Modelo:";
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPlaca.ForeColor = SystemColors.Control;
            lblPlaca.Location = new Point(22, 79);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(49, 21);
            lblPlaca.TabIndex = 2;
            lblPlaca.Text = "Placa:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCliente.ForeColor = SystemColors.Control;
            lblCliente.Location = new Point(22, 43);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(61, 21);
            lblCliente.TabIndex = 1;
            lblCliente.Text = "Cliente:";
            // 
            // grpMovimentacao
            // 
            grpMovimentacao.Controls.Add(dtInfoHrSaida);
            grpMovimentacao.Controls.Add(dtInfoDtSaida);
            grpMovimentacao.Controls.Add(txtDtHoraEntrada);
            grpMovimentacao.Controls.Add(lblHoraEntrada);
            grpMovimentacao.Controls.Add(lblDataEntrada);
            grpMovimentacao.Controls.Add(lblDataHoraEntrada);
            grpMovimentacao.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpMovimentacao.ForeColor = Color.FromArgb(135, 61, 224);
            grpMovimentacao.Location = new Point(346, 191);
            grpMovimentacao.Name = "grpMovimentacao";
            grpMovimentacao.Size = new Size(443, 106);
            grpMovimentacao.TabIndex = 4;
            grpMovimentacao.TabStop = false;
            grpMovimentacao.Text = "Movimentação";
            // 
            // dtInfoHrSaida
            // 
            dtInfoHrSaida.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoHrSaida.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoHrSaida.Format = DateTimePickerFormat.Time;
            dtInfoHrSaida.Location = new Point(337, 62);
            dtInfoHrSaida.Name = "dtInfoHrSaida";
            dtInfoHrSaida.ShowUpDown = true;
            dtInfoHrSaida.Size = new Size(82, 25);
            dtInfoHrSaida.TabIndex = 8;
            dtInfoHrSaida.Value = new DateTime(2026, 11, 26, 11, 1, 30, 0);
            // 
            // dtInfoDtSaida
            // 
            dtInfoDtSaida.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoDtSaida.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoDtSaida.Format = DateTimePickerFormat.Short;
            dtInfoDtSaida.ImeMode = ImeMode.NoControl;
            dtInfoDtSaida.Location = new Point(102, 63);
            dtInfoDtSaida.Name = "dtInfoDtSaida";
            dtInfoDtSaida.Size = new Size(112, 25);
            dtInfoDtSaida.TabIndex = 7;
            // 
            // txtDtHoraEntrada
            // 
            txtDtHoraEntrada.Location = new Point(160, 24);
            txtDtHoraEntrada.Multiline = true;
            txtDtHoraEntrada.Name = "txtDtHoraEntrada";
            txtDtHoraEntrada.Size = new Size(175, 23);
            txtDtHoraEntrada.TabIndex = 6;
            // 
            // lblHoraEntrada
            // 
            lblHoraEntrada.AutoSize = true;
            lblHoraEntrada.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHoraEntrada.ForeColor = SystemColors.ControlLightLight;
            lblHoraEntrada.Location = new Point(220, 65);
            lblHoraEntrada.Name = "lblHoraEntrada";
            lblHoraEntrada.Size = new Size(111, 17);
            lblHoraEntrada.TabIndex = 4;
            lblHoraEntrada.Text = "Horario de Saída:";
            // 
            // lblDataEntrada
            // 
            lblDataEntrada.AutoSize = true;
            lblDataEntrada.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDataEntrada.ForeColor = SystemColors.Control;
            lblDataEntrada.Location = new Point(6, 66);
            lblDataEntrada.Name = "lblDataEntrada";
            lblDataEntrada.Size = new Size(93, 17);
            lblDataEntrada.TabIndex = 3;
            lblDataEntrada.Text = "Data de Saída:";
            // 
            // lblDataHoraEntrada
            // 
            lblDataHoraEntrada.AutoSize = true;
            lblDataHoraEntrada.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDataHoraEntrada.ForeColor = SystemColors.ControlLightLight;
            lblDataHoraEntrada.Location = new Point(6, 26);
            lblDataHoraEntrada.Name = "lblDataHoraEntrada";
            lblDataHoraEntrada.Size = new Size(148, 17);
            lblDataHoraEntrada.TabIndex = 2;
            lblDataHoraEntrada.Text = "Data / Hora de Entrada:";
            lblDataHoraEntrada.Click += lblVagaSelecionada_Click;
            // 
            // btnRegistrarEntrada
            // 
            btnRegistrarEntrada.BackColor = Color.FromArgb(128, 255, 128);
            btnRegistrarEntrada.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarEntrada.Location = new Point(25, 394);
            btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            btnRegistrarEntrada.Size = new Size(146, 44);
            btnRegistrarEntrada.TabIndex = 0;
            btnRegistrarEntrada.Text = "Registrar Saida";
            btnRegistrarEntrada.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(255, 192, 192);
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(182, 394);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(146, 44);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // grpCalculo
            // 
            grpCalculo.Controls.Add(panel1);
            grpCalculo.Controls.Add(txtInfoTarifa);
            grpCalculo.Controls.Add(txtInfoTempoPermanencia);
            grpCalculo.Controls.Add(lblTarifaVigente);
            grpCalculo.Controls.Add(lblTempoPermanencia);
            grpCalculo.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCalculo.ForeColor = Color.FromArgb(135, 61, 224);
            grpCalculo.Location = new Point(346, 303);
            grpCalculo.Name = "grpCalculo";
            grpCalculo.Size = new Size(443, 135);
            grpCalculo.TabIndex = 5;
            grpCalculo.TabStop = false;
            grpCalculo.Text = "Cáculo do Estacionamento";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 255, 192);
            panel1.Controls.Add(lblValorAPagar);
            panel1.Controls.Add(txtValorAPagar);
            panel1.Location = new Point(22, 94);
            panel1.Name = "panel1";
            panel1.Size = new Size(412, 30);
            panel1.TabIndex = 11;
            panel1.Paint += panel1_Paint;
            // 
            // lblValorAPagar
            // 
            lblValorAPagar.AutoSize = true;
            lblValorAPagar.Location = new Point(3, 4);
            lblValorAPagar.Name = "lblValorAPagar";
            lblValorAPagar.Size = new Size(106, 20);
            lblValorAPagar.TabIndex = 9;
            lblValorAPagar.Text = "Valor a Pagar:";
            // 
            // txtValorAPagar
            // 
            txtValorAPagar.AutoSize = true;
            txtValorAPagar.Location = new Point(322, 5);
            txtValorAPagar.Name = "txtValorAPagar";
            txtValorAPagar.Size = new Size(72, 20);
            txtValorAPagar.TabIndex = 10;
            txtValorAPagar.Text = "R$ 00,00";
            // 
            // txtInfoTarifa
            // 
            txtInfoTarifa.Location = new Point(201, 58);
            txtInfoTarifa.Multiline = true;
            txtInfoTarifa.Name = "txtInfoTarifa";
            txtInfoTarifa.Size = new Size(175, 23);
            txtInfoTarifa.TabIndex = 5;
            // 
            // txtInfoTempoPermanencia
            // 
            txtInfoTempoPermanencia.Location = new Point(201, 28);
            txtInfoTempoPermanencia.Multiline = true;
            txtInfoTempoPermanencia.Name = "txtInfoTempoPermanencia";
            txtInfoTempoPermanencia.Size = new Size(175, 23);
            txtInfoTempoPermanencia.TabIndex = 4;
            txtInfoTempoPermanencia.TextChanged += txtInfoTempoPermanencia_TextChanged;
            // 
            // lblTarifaVigente
            // 
            lblTarifaVigente.AutoSize = true;
            lblTarifaVigente.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTarifaVigente.ForeColor = SystemColors.Control;
            lblTarifaVigente.Location = new Point(22, 58);
            lblTarifaVigente.Name = "lblTarifaVigente";
            lblTarifaVigente.Size = new Size(91, 17);
            lblTarifaVigente.TabIndex = 2;
            lblTarifaVigente.Text = "Tarifa Vigente:";
            // 
            // lblTempoPermanencia
            // 
            lblTempoPermanencia.AutoSize = true;
            lblTempoPermanencia.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTempoPermanencia.ForeColor = SystemColors.Control;
            lblTempoPermanencia.Location = new Point(22, 30);
            lblTempoPermanencia.Name = "lblTempoPermanencia";
            lblTempoPermanencia.Size = new Size(148, 17);
            lblTempoPermanencia.TabIndex = 1;
            lblTempoPermanencia.Text = "Tempo de Permanência:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(327, -5);
            label6.Name = "label6";
            label6.Size = new Size(52, 86);
            label6.TabIndex = 23;
            label6.Text = "|";
            label6.Click += label6_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(138, -3);
            label5.Name = "label5";
            label5.Size = new Size(52, 86);
            label5.TabIndex = 22;
            label5.Text = "|";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(361, 42);
            label4.Name = "label4";
            label4.Size = new Size(443, 21);
            label4.TabIndex = 21;
            label4.Text = "Finaliza a movimentação e calcula o valor do estacionamento.  ";
            label4.Click += label4_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(425, 10);
            label2.Name = "label2";
            label2.Size = new Size(185, 32);
            label2.TabIndex = 20;
            label2.Text = "Registrar Saida";
            label2.Click += label2_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ControlLightLight;
            label7.Location = new Point(172, 23);
            label7.Name = "label7";
            label7.Size = new Size(163, 40);
            label7.TabIndex = 19;
            label7.Text = "UrbanPark";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.directions_car_80dp_E3E3E3_FILL0_wght400_GRAD0_opsz48;
            pictureBox1.Location = new Point(40, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 80);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 18;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(-2, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(804, 89);
            panel2.TabIndex = 3;
            panel2.Paint += panel2_Paint;
            // 
            // frmRegistrarSaida
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 16, 25);
            ClientSize = new Size(800, 450);
            Controls.Add(grpCalculo);
            Controls.Add(panel2);
            Controls.Add(btnCancelar);
            Controls.Add(grpMovimentacao);
            Controls.Add(btnRegistrarEntrada);
            Controls.Add(grpDadosVeiculo);
            Controls.Add(grpBuscarVeiculo);
            Controls.Add(label1);
            Name = "frmRegistrarSaida";
            Text = "frmRegistarSaida";
            Load += frmRegistrarSaida_Load;
            grpBuscarVeiculo.ResumeLayout(false);
            grpBuscarVeiculo.PerformLayout();
            grpDadosVeiculo.ResumeLayout(false);
            grpDadosVeiculo.PerformLayout();
            grpMovimentacao.ResumeLayout(false);
            grpMovimentacao.PerformLayout();
            grpCalculo.ResumeLayout(false);
            grpCalculo.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private GroupBox grpBuscarVeiculo;
        private GroupBox grpDadosVeiculo;
        private GroupBox grpMovimentacao;
        private Label lblPlacaVeiculo;
        private TextBox txtCorModelo;
        private TextBox txtPlacaCliente;
        private TextBox txtNomeCliente;
        private Label lblCorModelo;
        private Label lblPlaca;
        private Label lblCliente;
        private Label lblDataEntrada;
        private Label lblDataHoraEntrada;
        private DateTimePicker dtInfoHrSaida;
        private DateTimePicker dtInfoDtSaida;
        private TextBox txtDtHoraEntrada;
        private Label lblHoraEntrada;
        private MaskedTextBox mskPlacaveiculo;
        private Button btnBuscarPorPlaca;
        private TextBox txtNumeroVaga;
        private Label lblNumeroVaga;
        private Button btnRegistrarEntrada;
        private Button btnCancelar;
        private GroupBox grpCalculo;
        private Panel panel1;
        private Label lblValorAPagar;
        private Label txtValorAPagar;
        private TextBox txtInfoTarifa;
        private TextBox txtInfoTempoPermanencia;
        private Label lblTarifaVigente;
        private Label lblTempoPermanencia;
        private Panel panel2;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label2;
        private Label label7;
        private PictureBox pictureBox1;
    }
}