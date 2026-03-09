﻿using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Sprint_1_Ford_Enter_Lanchonete
{
    public class SistemaGestaoUI
    {
        private readonly IRepositorioDePessoas _repositorio;

        // Injeção de Dependência via construtor
        public SistemaGestaoUI(IRepositorioDePessoas repositorio)
        {
            _repositorio = repositorio;
        }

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
                Console.Write("Nome: ");
                string nome = Console.ReadLine();

                Console.Write("CPF: ");
                string cpf = Console.ReadLine();

                Console.Write("Data de Nascimento (dd/MM/yyyy): ");
                if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dataNascimento))
                {
                    Console.WriteLine("Formato de data inválido. Use dd/MM/yyyy.");
                    Pausar();
                    return;
                }

                Console.Write("Matrícula: ");
                string matricula = Console.ReadLine();

                Aluno aluno = new Aluno(nome, cpf, dataNascimento, matricula);

                Console.Write("Deseja adicionar notas agora? (s/n): ");
                if (Console.ReadLine()?.ToLower() == "s")
                {
                    do
                    {
                        Console.Write("Digite a nota (0-10): ");
                        if (double.TryParse(Console.ReadLine(), out double nota))
                        {
                            try
                            {
                                aluno.AdicionarNota(nota);
                                Console.WriteLine("Nota adicionada com sucesso.");
                            }
                            catch (ArgumentException ex)
                            {
                                Console.WriteLine($"Erro: {ex.Message}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Entrada inválida. Por favor, digite um número.");
                        }
                        Console.Write("Adicionar outra nota? (s/n): ");
                    } while (Console.ReadLine()?.ToLower() == "s");
                }

                _repositorio.Adicionar(aluno);
                Console.WriteLine("\nAluno cadastrado com sucesso!");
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
                Console.Write("Nome: ");
                string nome = Console.ReadLine();

                Console.Write("CPF: ");
                string cpf = Console.ReadLine();

                Console.Write("Data de Nascimento (dd/MM/yyyy): ");
                if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dataNascimento))
                {
                    Console.WriteLine("Formato de data inválido. Use dd/MM/yyyy.");
                    Pausar();
                    return;
                }

                Console.Write("Salário: ");
                if (!double.TryParse(Console.ReadLine(), out double salario) || salario < 0)
                {
                    Console.WriteLine("Salário inválido. Digite um valor numérico positivo.");
                    Pausar();
                    return;
                }

                Professor professor = new Professor(nome, cpf, dataNascimento, salario);

                Console.Write("Deseja adicionar turmas? (s/n): ");
                if (Console.ReadLine()?.ToLower() == "s")
                {
                    do
                    {
                        Console.Write("Nome da turma: ");
                        string turma = Console.ReadLine();
                        try
                        {
                            professor.AdicionarTurma(turma);
                            Console.WriteLine("Turma adicionada com sucesso.");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Erro: {ex.Message}");
                        }
                        Console.Write("Adicionar outra turma? (s/n): ");
                    } while (Console.ReadLine()?.ToLower() == "s");
                }

                _repositorio.Adicionar(professor);
                Console.WriteLine("\nProfessor cadastrado com sucesso!");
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
            var pessoas = _repositorio.ObterTodos();
            if (!pessoas.Any())
            {
                Console.WriteLine("Nenhuma pessoa cadastrada no sistema.");
            }
            else
            {
                foreach (var pessoa in pessoas)
                {
                    Console.WriteLine(pessoa);
                    Console.WriteLine("-----------------------------------");
                }
            }
            Pausar();
        }

        private void CalcularEstatisticas()
        {
            Console.Clear();
            Console.WriteLine("--- Estatísticas do Sistema ---");
            var pessoas = _repositorio.ObterTodos().ToList(); // Materializa a lista para múltiplas consultas
            if (!pessoas.Any())
            {
                Console.WriteLine("Nenhuma pessoa cadastrada para calcular estatísticas.");
            }
            else
            {
                var alunos = pessoas.OfType<Aluno>().ToList();
                var professores = pessoas.OfType<Professor>().ToList();

                Console.WriteLine($"Total de Pessoas: {pessoas.Count}");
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

        private void Pausar()
        {
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}