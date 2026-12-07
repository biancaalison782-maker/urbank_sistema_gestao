using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackUrbanPark.Model
{
    public class Cliente
    {
        string nome;
        string cpf;
        string telefone;
        string email;
        DateTime data_cadastro;

        public Cliente(string nome, string cpf, string telefone, string email, DateTime data_cadastro)
        {
            this.Nome = nome;
            this.Cpf = cpf;
            this.Telefone = telefone;
            this.Email = email;
            this.Data_cadastro = data_cadastro;
        }

        public string Nome { get => nome; set => nome = value; }
        public string Cpf { get => cpf; set => cpf = value; }
        public string Telefone { get => telefone; set => telefone = value; }
        public string Email { get => email; set => email = value; }
        public DateTime Data_cadastro { get => data_cadastro; set => data_cadastro = value; }
    }
}
