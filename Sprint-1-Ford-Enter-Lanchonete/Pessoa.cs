using System;

namespace Sprint_1_Ford_Enter_Lanchonete
{
    public abstract class Pessoa
    {
        public string Nome { get; set; }
        public string CPF { get; set; }
        public DateTime DataNascimento { get; set; }

        protected Pessoa(string nome, string cpf, DateTime dataNascimento)
        {
            Nome = nome;
            CPF = cpf;
            DataNascimento = dataNascimento;
        }

        public override string ToString()
        {
            return $"Nome: {Nome} | CPF: {CPF} | Data de Nascimento: {DataNascimento:dd/MM/yyyy}";
        }
    }
}
