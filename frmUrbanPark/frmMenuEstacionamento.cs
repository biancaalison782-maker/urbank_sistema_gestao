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
    public partial class frmMenuEstacionamento : Form
    {
        public frmMenuEstacionamento()
        {
            InitializeComponent();
        }
        // OPÇÃO 1 - CADASTRAR CLIENTE
        private void btnCadastrarCliente_Click(object sender, EventArgs e)
        {
            frmCadastroCliente formulario = new frmCadastroCliente();
            formulario.ShowDialog();
        }

        // OPÇÃO 2 - CADASTRAR VEÍCULO
        private void btnCadastrarVeiculo_Click(object sender, EventArgs e)
        {
            frmCadastroVeiculo formulario = new frmCadastroVeiculo();
            formulario.ShowDialog();
        }

        // OPÇÃO 3 - SAIR
        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                "Deseja realmente sair do UrbanPark?",
                "Sair",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmMenuEstacionamento_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

     
    }
}
