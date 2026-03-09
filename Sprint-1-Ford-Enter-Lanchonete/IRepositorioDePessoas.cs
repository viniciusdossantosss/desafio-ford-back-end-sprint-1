using System.Collections.Generic;

namespace Sprint_1_Ford_Enter_Lanchonete
{
    public interface IRepositorioDePessoas
    {
        void Adicionar(Pessoa pessoa);
        IEnumerable<Pessoa> ObterTodos();
    }
}