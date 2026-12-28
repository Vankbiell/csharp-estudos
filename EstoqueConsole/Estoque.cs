public class Estoque
{
    private List<Produto> _produtos = new();
    public void Adicionar(Produto produto)
    {
        _produtos.Add(produto);
    }
    public IReadOnlyList<Produto> Listar()
    {
        return _produtos;
    }
    public decimal ValorTotalEmEstoque()
    {
        decimal total = 0;
        foreach (Produto p in _produtos)
        {
            total += (p.Preco * p.Quantidade);
        }
        return total;
    }

    public Produto? BuscarPorNome(string nomeBusca)
    {
        foreach (Produto p in _produtos)
        {
            if (string.Equals(nomeBusca,p.Nome, StringComparison.OrdinalIgnoreCase))
            {
                return p;
            }
        }
        return null;
    }

    public bool Remover(string nomeRemover)
    {
        foreach (Produto p in _produtos)
        {
            if (nomeRemover == p.Nome)
            {
                _produtos.RemoveAt();
                return true;
            }
            return false;
        }
    }
}