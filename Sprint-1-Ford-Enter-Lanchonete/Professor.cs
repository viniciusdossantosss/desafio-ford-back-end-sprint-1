using System;
using System.Collections.Generic;
using System.Linq;

namespace Sprint_1_Ford_Enter_Lanchonete
{
    public class Professor : Pessoa
    {
        public double Salario { get; set; }
        public List<string> Turmas { get; private set; }

        public Professor(string nome, string cpf, DateTime dataNascimento, double salario)
            : base(nome, cpf, dataNascimento)
        {
            Salario = salario;
            Turmas = new List<string>();
        }

        public void AdicionarTurma(string turma)
        {
            if (string.IsNullOrWhiteSpace(turma))
            {
                throw new ArgumentException("O nome da turma não pode ser vazio.");
            }
            Turmas.Add(turma);
        }

        public override string ToString()
        {
            string turmasStr = Turmas.Any() ? string.Join(", ", Turmas) : "Nenhuma turma registrada";
            return $"{base.ToString()}\nSalário: {Salario:C}\nTurmas: {turmasStr}";
        }
    }
}
