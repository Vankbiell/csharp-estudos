// Instâciação da classe Estoque
Estoque estoque = new();
estoque.Adicionar(new Produto("Caneta", 2.50m, 100));
estoque.Adicionar(new Produto("Caderno", 29.90m, 20));
estoque.Adicionar(new Produto("Lápis", 2.00m, 150));

// Metôdo para listar os produtos na lista
foreach (Produto p in estoque.Listar())
{
    Console.WriteLine($"{p.Nome} - {p.Preco:C} - {p.Quantidade}");
}

// Metôdo para calacular o total em estoque
Console.WriteLine($"O valor total em estoque é: {estoque.ValorTotalEmEstoque():C}");

// Metôdo para busca de produtos pelo nome
Console.WriteLine("Informe qual é o nome do produto que quer pesquisar:");
string nomeBusca = Console.ReadLine() ?? "";
Produto? encontrado = estoque.BuscarPorNome(nomeBusca);
if (encontrado is null)
{
    Console.WriteLine("Produto não encontrado.");
}
else
{
    Console.WriteLine($"{encontrado.Nome} - {encontrado.Preco:C} - {encontrado.Quantidade}");
}

Console.WriteLine("Informe um produto para remover:");
string nomeRemover = Console.ReadLine() ?? "";
bool resbool = estoque.Remover(nomeRemover);

if (resbool == true)
{
    Console.WriteLine("Produto removido");
}
else
{
    Console.WriteLine("Produto não removido \n");
}


Console.WriteLine("Sua lista atualizada \n");
foreach (Produto p in estoque.Listar())
{
    Console.WriteLine($"{p.Nome} - {p.Preco:C} - {p.Quantidade}");
}

estoque.Adicionar(new ProdutoPerecivel("Leite", 8.90m, 20, new DateOnly(2026, 12, 31)));
estoque.Adicionar(new ProdutoPerecivel("Iogurte", 6.50m, 50, new DateOnly(2027, 06, 26)));

Console.WriteLine("\nSua lista atualizada");
foreach (Produto p in estoque.Listar())
{
    if (p is ProdutoPerecivel perecivel){
        Console.WriteLine($"{perecivel.Nome} - {perecivel.Preco:C} - {perecivel.Quantidade} - {perecivel.Validade}");  
    }
    else
    {
         Console.WriteLine($"{p.Nome} - {p.Preco:C} - {p.Quantidade}");
    }
}