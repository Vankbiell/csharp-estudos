// Declaro que essa nova classe é uma filha da classe Produto
public class ProdutoPerecivel : Produto
{
    // Informo/ atribuo validade a produto precivél
    public DateOnly Validade { get; set; }

    public ProdutoPerecivel(string nome, decimal preco, int quantidade, DateOnly validade) : base(nome, preco, quantidade)
    {
        Validade = validade;
    }
    public bool EstaVencido()
    {
        return Validade >= DateOnly.FromDateTime(DateTime.Now);
    }
}