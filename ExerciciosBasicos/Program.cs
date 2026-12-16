Console.WriteLine("Exercício 1 - Soma");
ExercicioSoma();

static int Somar(List<int> numeros)
{
    int soma = 0;
    foreach (int n in numeros)
    {
        soma += n;
    }
    return soma;
}

static void ExercicioSoma()
{
    List<int> lista = new() { 5, -5 };
    int resultado = Somar(lista);
    int qtd = lista.Count;
    if (qtd == 0)
    {
        Console.WriteLine($"A lista está vazia!");
    }
    else
    {
        // Mostra os números de uma lista juntando todos os elementos em uma unica string
        Console.WriteLine($"Essa é a lista: {string.Join(", ",lista)} e a soma desses números é: {resultado}");
    }
}

