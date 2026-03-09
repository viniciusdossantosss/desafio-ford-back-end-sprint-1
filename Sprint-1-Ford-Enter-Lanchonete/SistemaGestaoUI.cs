
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Sprint_1_Ford_Enter_Lanchonete
{
    public class SistemaGestaoUI
    {
        private readonly List<Pessoa> _pessoas = new List<Pessoa>();

        public void Executar()
        {
            bool continuar = true;
            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("===================================");
                Console.WriteLine("=== Sistema de Gestão Escolar ===");
                Console.WriteLine("===================================");
                Console.WriteLine("1. Cadastrar Aluno");
                Console.WriteLine("2. Cadastrar Professor");
                Console.WriteLine("3. Listar Todas as Pessoas");
                Console.WriteLine("4. Exibir Estatísticas");
                Console.WriteLine("5. Sair");
                Console.WriteLine("===================================");
                Console.Write("Escolha uma opção: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        CadastrarAluno();
                        break;
                    case "2":
                        CadastrarProfessor();
                        break;
                    case "3":
                        ListarPessoas();
                        break;
                    case "4":
                        CalcularEstatisticas();
                        break;
                    case "5":
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("Opção inválida! Pressione qualquer tecla para tentar novamente.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void CadastrarAluno()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("--- Cadastro de Aluno ---");
                
                var dadosComuns = LerDadosComuns();
                if (dadosComuns == null) return; // Usuário errou a data ou cancelou

                Console.Write("Matrícula: ");
                string matricula = Console.ReadLine();
                
                // A validação agora ocorre no construtor. Se falhar, cai no catch abaixo.
                Aluno aluno = new Aluno(dadosComuns.Value.nome, dadosComuns.Value.cpf, dadosComuns.Value.dataNascimento, matricula);

                Console.WriteLine("Digite as notas (ou 'fim' para encerrar):");
                while (true)
                {
                    Console.Write("Nota: ");
                    string entrada = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(entrada) || entrada.ToLower() == "fim") break;

                    if (double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out double nota))
                    {
                        try { aluno.AdicionarNota(nota); }
                        catch (ArgumentException ex) { Console.WriteLine($"Erro: {ex.Message}"); }
                    }
                    else
                    {
                        Console.WriteLine("Valor inválido. Digite um número.");
                    }
                }

                _pessoas.Add(aluno);
                Console.WriteLine("\nAluno cadastrado com sucesso!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\nErro de validação: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nOcorreu um erro inesperado: {ex.Message}");
            }
            Pausar();
        }

        private void CadastrarProfessor()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("--- Cadastro de Professor ---");
                
                var dadosComuns = LerDadosComuns();
                if (dadosComuns == null) return;

                Console.Write("Salário: ");
                if (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out double salario))
                {
                    Console.WriteLine("Salário inválido. Digite um valor numérico.");
                    Pausar();
                    return;
                }

                // Se o salário for negativo, o construtor do Professor lança exceção
                Professor professor = new Professor(dadosComuns.Value.nome, dadosComuns.Value.cpf, dadosComuns.Value.dataNascimento, salario);

                Console.WriteLine("Digite as turmas (ou 'fim' para encerrar):");
                while (true)
                {
                    Console.Write("Turma: ");
                    string turma = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(turma) || turma.ToLower() == "fim") break;

                    try { professor.AdicionarTurma(turma); }
                    catch (ArgumentException ex) { Console.WriteLine($"Erro: {ex.Message}"); }
                }

                _pessoas.Add(professor);
                Console.WriteLine("\nProfessor cadastrado com sucesso!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\nErro de validação: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nOcorreu um erro inesperado: {ex.Message}");
            }
            Pausar();
        }

        private void ListarPessoas()
        {
            Console.Clear();
            Console.WriteLine("--- Lista de Pessoas Cadastradas ---");
            if (!_pessoas.Any())
            {
                Console.WriteLine("Nenhuma pessoa cadastrada no sistema.");
            }
            else
            {
                foreach (var pessoa in _pessoas)
                {
                    Console.WriteLine(pessoa.ObterDadosFormatados());
                    Console.WriteLine("-----------------------------------");
                }
            }
            Pausar();
        }

        private void CalcularEstatisticas()
        {
            Console.Clear();
            Console.WriteLine("--- Estatísticas do Sistema ---");
            if (!_pessoas.Any())
            {
                Console.WriteLine("Nenhuma pessoa cadastrada para calcular estatísticas.");
            }
            else
            {
                var alunos = _pessoas.OfType<Aluno>().ToList();
                var professores = _pessoas.OfType<Professor>().ToList();

                Console.WriteLine($"Total de Pessoas: {_pessoas.Count}");
                Console.WriteLine($"Total de Alunos: {alunos.Count}");
                Console.WriteLine($"Total de Professores: {professores.Count}");

                if (alunos.Any())
                {
                    var alunosComNotas = alunos.Where(a => a.Notas.Any()).ToList();
                    if (alunosComNotas.Any())
                    {
                        var mediaGeral = alunosComNotas.Average(a => a.CalcularMedia());
                        Console.WriteLine($"Média Geral das Notas dos Alunos: {mediaGeral:F2}");
                    }
                    else
                    {
                        Console.WriteLine("Nenhum aluno possui notas registradas.");
                    }
                }

                if (professores.Any())
                {
                    var totalSalarios = professores.Sum(p => p.Salario);
                    var mediaSalarial = professores.Average(p => p.Salario);
                    Console.WriteLine($"Soma dos Salários dos Professores: {totalSalarios:C}");
                    Console.WriteLine($"Média Salarial dos Professores: {mediaSalarial:C}");
                }
            }
            Pausar();
        }

        // Método auxiliar para evitar duplicação de código (DRY)
        private (string nome, string cpf, DateTime dataNascimento)? LerDadosComuns()
        {
            Console.Write("Nome: ");
            string nome = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(nome))
            {
                Console.WriteLine("O nome não pode ser vazio.");
                Pausar();
                return null;
            }

            Console.Write("CPF: ");
            string cpf = Console.ReadLine();
            

            if (string.IsNullOrWhiteSpace(cpf))
            {
                Console.WriteLine("O CPF não pode ser vazio.");
                Pausar();
                return null;
            }

            Console.Write("Data de Nascimento (dd/MM/yyyy): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dataNascimento))
            {
                Console.WriteLine("Formato de data inválido. Use dd/MM/yyyy.");
                Pausar();
                return null;
            }
            return (nome, cpf, dataNascimento);
        }

        private void Pausar()
        {
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}