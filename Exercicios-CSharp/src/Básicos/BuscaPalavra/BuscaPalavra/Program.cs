TestaBuscarPalavra();
void TestaBuscarPalavra()
{
    string[] arraydePalavras = new string[5];

    for (int i = 0; i < arraydePalavras.Length; i++)
    {
        Console.WriteLine($"Digite a {i + 1}ª palavra:");
        arraydePalavras[i] = Console.ReadLine();
    }

    Console.WriteLine("Digite palavra a ser encontrada: ");
    string busca = Console.ReadLine();

    bool encontrada = false;

    foreach (string palavra in arraydePalavras)
    {
        if (palavra.Equals(busca))
        {
            encontrada = true;
            break;
        }
    }

    if (encontrada)
    {
        Console.WriteLine($"A palavra '{busca}' foi encontrada!");
    }
    else
    {
        Console.WriteLine($"A palavra '{busca}' não foi encontrada!");
    }
}
