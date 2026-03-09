using System.Collections.Generic;

namespace Sprint_1_Ford_Enter_Lanchonete
{
    public class PessoaRepositorioEmMemoria : IRepositorioDePessoas
    {
        private readonly List<Pessoa> _pessoas = new List<Pessoa>();

        public void Adicionar(Pessoa pessoa)
        {
            _pessoas.Add(pessoa);
        }

        public IEnumerable<Pessoa> ObterTodos()
        {
            return _pessoas;
        }
    }
}