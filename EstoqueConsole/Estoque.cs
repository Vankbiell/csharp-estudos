public class Estoque
{
    private List<Produto> _produtos = new();
    public void Adicionar(Produto produto)
    {
        _produtos = Produto.Add(produto);
    }
}