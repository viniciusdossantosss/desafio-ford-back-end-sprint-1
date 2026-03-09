using System;

namespace Sprint_1_Ford_Enter_Lanchonete
{
    public abstract class Pessoa : IMostrarDados
    {
        public string Nome { get; private set; }
        public string CPF { get; private set; }
        public DateTime DataNascimento { get; private set; }

        protected Pessoa(string nome, string cpf, DateTime dataNascimento)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("O nome não pode ser vazio ou nulo.", nameof(nome));
            }

            if (string.IsNullOrWhiteSpace(cpf))
            {
                throw new ArgumentException("O CPF não pode ser vazio ou nulo.", nameof(cpf));
            }

            if (dataNascimento > DateTime.Now)
            {
                throw new ArgumentException("A data de nascimento não pode ser no futuro.", nameof(dataNascimento));
            }

            Nome = nome;
            CPF = cpf;
            DataNascimento = dataNascimento;
        }

        public virtual string ObterDadosFormatados()
        {
            return $"Nome: {Nome} | CPF: {CPF} | Data de Nascimento: {DataNascimento:dd/MM/yyyy}";
        }
    }
}
