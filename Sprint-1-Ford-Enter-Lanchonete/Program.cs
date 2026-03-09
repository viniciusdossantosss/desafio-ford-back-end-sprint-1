﻿namespace Sprint_1_Ford_Enter_Lanchonete
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Criamos a dependência (o repositório)
            IRepositorioDePessoas repositorio = new PessoaRepositorioEmMemoria();

            // 2. Injetamos a dependência na classe que precisa dela
            var sistemaUI = new SistemaGestaoUI(repositorio);
            sistemaUI.Executar();
        }
    }
}
