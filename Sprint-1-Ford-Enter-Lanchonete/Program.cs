using System;

namespace Sprint_1_Ford_Enter_Lanchonete
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                var sistemaUI = new SistemaGestaoUI();
                sistemaUI.Executar();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocorreu um erro fatal na aplicação.");
                Console.WriteLine($"Detalhes: {ex.Message}");
            }
        }
    }
}
