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
            textBox2 = new TextBox();
            label3 = new Label();
            txtInfoTarifa = new TextBox();
            txtInfoTempoPermanencia = new TextBox();
            lblTarifaVigente = new Label();
            lblTempoPermanencia = new Label();
            picLogo = new PictureBox();
            grpBuscarVeiculo.SuspendLayout();
            grpDadosVeiculo.SuspendLayout();
            grpMovimentacao.SuspendLayout();
            grpCalculo.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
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
            grpBuscarVeiculo.Controls.Add(btnBuscarPorPlaca);
            grpBuscarVeiculo.Controls.Add(mskPlacaveiculo);
            grpBuscarVeiculo.Controls.Add(lblPlacaVeiculo);
            grpBuscarVeiculo.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpBuscarVeiculo.ForeColor = SystemColors.HotTrack;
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
            btnBuscarPorPlaca.Location = new Point(329, 32);
            btnBuscarPorPlaca.Name = "btnBuscarPorPlaca";
            btnBuscarPorPlaca.Size = new Size(138, 36);
            btnBuscarPorPlaca.TabIndex = 2;
            btnBuscarPorPlaca.Text = "buscar por placa";
            btnBuscarPorPlaca.UseVisualStyleBackColor = false;
            btnBuscarPorPlaca.Click += button1_Click;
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
            lblPlacaVeiculo.ForeColor = SystemColors.Desktop;
            lblPlacaVeiculo.Location = new Point(22, 41);
            lblPlacaVeiculo.Name = "lblPlacaVeiculo";
            lblPlacaVeiculo.Size = new Size(124, 21);
            lblPlacaVeiculo.TabIndex = 0;
            lblPlacaVeiculo.Text = "Placa de Veículo:";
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
            grpDadosVeiculo.ForeColor = SystemColors.HotTrack;
            grpDadosVeiculo.Location = new Point(13, 186);
            grpDadosVeiculo.Name = "grpDadosVeiculo";
            grpDadosVeiculo.Size = new Size(327, 179);
            grpDadosVeiculo.TabIndex = 3;
            grpDadosVeiculo.TabStop = false;
            grpDadosVeiculo.Text = "Dados Do Veículo";
            // 
            // txtNumeroVaga
            // 
            txtNumeroVaga.Location = new Point(133, 141);
            txtNumeroVaga.Multiline = true;
            txtNumeroVaga.Name = "txtNumeroVaga";
            txtNumeroVaga.Size = new Size(175, 23);
            txtNumeroVaga.TabIndex = 8;
            // 
            // lblNumeroVaga
            // 
            lblNumeroVaga.AutoSize = true;
            lblNumeroVaga.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNumeroVaga.ForeColor = SystemColors.Desktop;
            lblNumeroVaga.Location = new Point(24, 143);
            lblNumeroVaga.Name = "lblNumeroVaga";
            lblNumeroVaga.Size = new Size(47, 21);
            lblNumeroVaga.TabIndex = 7;
            lblNumeroVaga.Text = "Vaga:";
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
            lblCorModelo.ForeColor = SystemColors.Desktop;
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
            lblPlaca.ForeColor = SystemColors.Desktop;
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
            lblCliente.ForeColor = SystemColors.Desktop;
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
            grpMovimentacao.ForeColor = SystemColors.HotTrack;
            grpMovimentacao.Location = new Point(346, 191);
            grpMovimentacao.Name = "grpMovimentacao";
            grpMovimentacao.Size = new Size(443, 95);
            grpMovimentacao.TabIndex = 4;
            grpMovimentacao.TabStop = false;
            grpMovimentacao.Text = "Movimentação";
            // 
            // dtInfoHrSaida
            // 
            dtInfoHrSaida.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoHrSaida.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoHrSaida.Format = DateTimePickerFormat.Time;
            dtInfoHrSaida.Location = new Point(337, 55);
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
            dtInfoDtSaida.Location = new Point(102, 53);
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
            lblHoraEntrada.ForeColor = SystemColors.Desktop;
            lblHoraEntrada.Location = new Point(220, 55);
            lblHoraEntrada.Name = "lblHoraEntrada";
            lblHoraEntrada.Size = new Size(111, 17);
            lblHoraEntrada.TabIndex = 4;
            lblHoraEntrada.Text = "Horario de Saída:";
            // 
            // lblDataEntrada
            // 
            lblDataEntrada.AutoSize = true;
            lblDataEntrada.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDataEntrada.ForeColor = SystemColors.Desktop;
            lblDataEntrada.Location = new Point(6, 55);
            lblDataEntrada.Name = "lblDataEntrada";
            lblDataEntrada.Size = new Size(93, 17);
            lblDataEntrada.TabIndex = 3;
            lblDataEntrada.Text = "Data de Saída:";
            // 
            // lblDataHoraEntrada
            // 
            lblDataHoraEntrada.AutoSize = true;
            lblDataHoraEntrada.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDataHoraEntrada.ForeColor = SystemColors.Desktop;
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
            btnRegistrarEntrada.Location = new Point(479, 410);
            btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            btnRegistrarEntrada.Size = new Size(146, 28);
            btnRegistrarEntrada.TabIndex = 0;
            btnRegistrarEntrada.Text = "Registrar Saida";
            btnRegistrarEntrada.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(255, 192, 192);
            btnCancelar.Location = new Point(631, 410);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(146, 27);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // grpCalculo
            // 
            grpCalculo.Controls.Add(panel1);
            grpCalculo.Controls.Add(textBox2);
            grpCalculo.Controls.Add(label3);
            grpCalculo.Controls.Add(txtInfoTarifa);
            grpCalculo.Controls.Add(txtInfoTempoPermanencia);
            grpCalculo.Controls.Add(lblTarifaVigente);
            grpCalculo.Controls.Add(lblTempoPermanencia);
            grpCalculo.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCalculo.ForeColor = SystemColors.HotTrack;
            grpCalculo.Location = new Point(346, 292);
            grpCalculo.Name = "grpCalculo";
            grpCalculo.Size = new Size(443, 112);
            grpCalculo.TabIndex = 5;
            grpCalculo.TabStop = false;
            grpCalculo.Text = "Cáculo do Estacionamento";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 255, 192);
            panel1.Controls.Add(lblValorAPagar);
            panel1.Controls.Add(txtValorAPagar);
            panel1.Location = new Point(22, 73);
            panel1.Name = "panel1";
            panel1.Size = new Size(412, 30);
            panel1.TabIndex = 11;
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
            // textBox2
            // 
            textBox2.Location = new Point(133, 141);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(175, 23);
            textBox2.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.Desktop;
            label3.Location = new Point(24, 143);
            label3.Name = "label3";
            label3.Size = new Size(47, 21);
            label3.TabIndex = 7;
            label3.Text = "Vaga:";
            // 
            // txtInfoTarifa
            // 
            txtInfoTarifa.Location = new Point(201, 48);
            txtInfoTarifa.Multiline = true;
            txtInfoTarifa.Name = "txtInfoTarifa";
            txtInfoTarifa.Size = new Size(175, 23);
            txtInfoTarifa.TabIndex = 5;
            // 
            // txtInfoTempoPermanencia
            // 
            txtInfoTempoPermanencia.Location = new Point(201, 21);
            txtInfoTempoPermanencia.Multiline = true;
            txtInfoTempoPermanencia.Name = "txtInfoTempoPermanencia";
            txtInfoTempoPermanencia.Size = new Size(175, 23);
            txtInfoTempoPermanencia.TabIndex = 4;
            // 
            // lblTarifaVigente
            // 
            lblTarifaVigente.AutoSize = true;
            lblTarifaVigente.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTarifaVigente.ForeColor = SystemColors.Desktop;
            lblTarifaVigente.Location = new Point(24, 44);
            lblTarifaVigente.Name = "lblTarifaVigente";
            lblTarifaVigente.Size = new Size(91, 17);
            lblTarifaVigente.TabIndex = 2;
            lblTarifaVigente.Text = "Tarifa Vigente:";
            // 
            // lblTempoPermanencia
            // 
            lblTempoPermanencia.AutoSize = true;
            lblTempoPermanencia.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTempoPermanencia.ForeColor = SystemColors.Desktop;
            lblTempoPermanencia.Location = new Point(22, 23);
            lblTempoPermanencia.Name = "lblTempoPermanencia";
            lblTempoPermanencia.Size = new Size(148, 17);
            lblTempoPermanencia.TabIndex = 1;
            lblTempoPermanencia.Text = "Tempo de Permanência:";
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.RegistrarSaidaUrbanPark;
            picLogo.Location = new Point(-18, -2);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(821, 90);
            picLogo.TabIndex = 6;
            picLogo.TabStop = false;
            // 
            // frmRegistrarSaida
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(picLogo);
            Controls.Add(grpCalculo);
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
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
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
        private TextBox textBox2;
        private Label label3;
        private TextBox txtInfoTarifa;
        private TextBox txtInfoTempoPermanencia;
        private Label lblTarifaVigente;
        private Label lblTempoPermanencia;
        private PictureBox picLogo;
    }
}