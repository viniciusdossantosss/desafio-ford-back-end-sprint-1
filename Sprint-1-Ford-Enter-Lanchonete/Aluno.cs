using System;
using System.Collections.Generic;
using System.Linq;

namespace Sprint_1_Ford_Enter_Lanchonete
{
    public class Aluno : Pessoa
    {
        public string Matricula { get; private set; }
        public List<double> Notas { get; private set; }

        public Aluno(string nome, string cpf, DateTime dataNascimento, string matricula)
            : base(nome, cpf, dataNascimento)
        {
            if (string.IsNullOrWhiteSpace(matricula))
            {
                throw new ArgumentException("A matrícula não pode ser vazia.", nameof(matricula));
            }

            Matricula = matricula;
            Notas = new List<double>();
        }

        public void AdicionarNota(double nota)
        {
            if (nota < 0 || nota > 10)
            {
                throw new ArgumentException("A nota deve estar entre 0 e 10.");
            }
            Notas.Add(nota);
        }

        public double CalcularMedia()
        {
            return Notas.Any() ? Notas.Average() : 0;
        }

        public override string ObterDadosFormatados()
        {
            string notasStr = Notas.Any() ? string.Join(", ", Notas) : "Nenhuma nota registrada";
            return $"{base.ObterDadosFormatados()}\nMatrícula: {Matricula}\nNotas: {notasStr}\nMédia: {CalcularMedia():F2}";
        }
    }
}
