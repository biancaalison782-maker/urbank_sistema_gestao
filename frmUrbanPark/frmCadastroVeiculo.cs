using BackUrbanPark.Model;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmUrbanPark
{
    
    public partial class frmCadastroVeiculo : Form

    {
        private int? idClienteSelecionado = null;

        public frmCadastroVeiculo()
        {
            InitializeComponent();
            txtNomeCliente.ReadOnly = true;

            txtCpf.Leave += txtCpf_Leave;
            btnCadastrar.Click += btnCadastrar_Click;
            btnLimpar.Click += btnLimpar_Click;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void txtCpf_Leave(object sender, EventArgs e)
        {
            string cpf = txtCpf.Text.Trim();

            idClienteSelecionado = null;
            txtNomeCliente.Clear();

            if (string.IsNullOrWhiteSpace(cpf))
                return;

            try
            {
                using (var conexao = new Conexao().ObterConexao())
                {
                    conexao.Open();

                    string sql = @"SELECT id_cliente, nome
                                   FROM cliente
                                   WHERE cpf = @cpf";

                    using (var comando = new MySqlCommand(sql, conexao))
                    {
                        comando.Parameters.AddWithValue("@cpf", cpf);

                        using (var reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                idClienteSelecionado =
                                    Convert.ToInt32(reader["id_cliente"]);

                                txtNomeCliente.Text =
                                    reader["nome"].ToString();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Cliente não encontrado!",
                                    "Aviso",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar cliente: " + ex.Message);
            }
        }

        // CADASTRAR VEÍCULO
        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (idClienteSelecionado == null)
            {
                MessageBox.Show("Busque um cliente válido pelo CPF!");
                txtCpf.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtPlaca.Text))
            {
                MessageBox.Show("Preencha o modelo e a placa!");
                return;
            }

            try
            {
                using (var conexao = new Conexao().ObterConexao())
                {
                    conexao.Open();

                    string sql = @"INSERT INTO veiculo
                                   (modelo, placa, id_cliente)
                                   VALUES
                                   (@modelo, @placa, @id_cliente)";

                    using (var comando = new MySqlCommand(sql, conexao))
                    {
                        comando.Parameters.AddWithValue(
                            "@modelo", txtModelo.Text.Trim());

                        comando.Parameters.AddWithValue(
                            "@placa", txtPlaca.Text.Trim().ToUpper());

                        comando.Parameters.AddWithValue(
                            "@id_cliente", idClienteSelecionado.Value);

                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Veículo cadastrado com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LimparCampos();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erro no banco de dados: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar veículo: " + ex.Message);
            }
        }

        // LIMPAR CAMPOS
        private void LimparCampos()
        {
            txtCpf.Clear();
            txtNomeCliente.Clear();
            txtModelo.Clear();
            txtPlaca.Clear();

            idClienteSelecionado = null;

            txtCpf.Focus();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
    }
}

