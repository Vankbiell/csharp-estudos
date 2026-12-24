Estoque estoque = new();
estoque.Adicionar(new Produto("Caneta", 2.50m, 100));
estoque.Adicionar(new Produto("Caderno", 29.90m, 20));
estoque.Adicionar(new Produto("Lápis", 2.00m, 150));

foreach (Produto p in estoque.Listar())
{
    Console.WriteLine($"{p.Nome} - {p.Preco:C} - {p.Quantidade}");
}