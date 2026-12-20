Console.WriteLine("Exercício 1 - Soma");
//ExercicioSoma();

Console.WriteLine("Exercício 2 - Contar Palavras");
ExercicioContarPalavra("Todo dia vejo que posso ser melhor do que ontem");

static int SomarLista(List<int> numeros)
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
    int resultado = SomarLista(lista);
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

static void ExercicioContarPalavra(string frase)
{
    Console.WriteLine(frase);
    List<string> palavras = new();
    string palavraAtual = "";
    foreach (char f in frase)
    {
        if (f != ' ')
        {
            palavraAtual += f;
        }
        else if(palavraAtual != "")
        {
            palavras.Add(palavraAtual);
            palavraAtual = "";
        }
        Console.WriteLine(palavraAtual);
    }
}

