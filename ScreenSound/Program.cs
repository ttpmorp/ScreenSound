#region SCREEN SOUND 01
/*// SCREEN SOUD

string mensagemDeBoasVindas = "Boas vindas ao Screen Sound";
//List<string> listaDasBandas = new List<string>();

Dictionary<string, List<int>> bandasRegistradas = new Dictionary<string, List<int>>();
bandasRegistradas.Add("Linkin Park", new List<int> { 10, 9, 8 });
bandasRegistradas.Add("The Beatles", new List<int>());
void ExibirLogo()
{
    Console.WriteLine(@"
░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░
");
    Console.WriteLine(mensagemDeBoasVindas);
}

void ExibirMenu()
{
    ExibirLogo();
    Console.WriteLine(@"Digite 1 para registrar uma banda");
    Console.WriteLine(@"Digite 2 para mostrar todas as bandas");
    Console.WriteLine(@"Digite 3 para avaliar uma banda");
    Console.WriteLine(@"Digite 4 para exibir a média de uma banda");
    Console.WriteLine(@"Digite 5 para sair");

    Console.Write("\nDigite a sua opção: ");
    string opcaoEscolhida = Console.ReadLine()!;
    int opcaoEscolhidaNumerica = int.Parse(opcaoEscolhida);

    switch (opcaoEscolhidaNumerica)
    {
        case 1:
            RegistrarBandas();
            break;
        case 2:
            MostrarBandasRegistrada();
            break;
        case 3:
            AvaliarUmaBanda();
            break;
        case 4:
            Console.WriteLine("Você escolheu a opção " + opcaoEscolhidaNumerica);
            break;
        case 5:
            Console.WriteLine("Você escolheu a opção " + opcaoEscolhidaNumerica);
            break;
        default:
            Console.WriteLine("Opção inválida, digite novamente");
            ExibirMenu();
            break;

    }

}


void RegistrarBandas()
{
    Console.Clear();
    ExibirTituloDaOpcao("Registro de bandas");
    Console.Write("Digite o nome da banda que deseja registrar: ");
    string nomeDaBanda = Console.ReadLine()!;
    bandasRegistradas.Add(nomeDaBanda, new List<int>());
    Console.Write($"A banda {nomeDaBanda} foi registrada com sucesso!");
    Thread.Sleep(2000);

    ExibirMenu();
}
void MostrarBandasRegistrada()
{
    Console.Clear();
    ExibirTituloDaOpcao("Exibindo todas as bandas registradas");
    // for (int i = 0; i < listaDasBandas.Count; i++)
    // {
    //     Console.WriteLine($"Banda {i + 1}: {listaDasBandas[i]}");
    // }
    foreach (string banda in bandasRegistradas.Keys)
    {
        Console.WriteLine($"Banda: {banda}");
    }
    Console.WriteLine("\nDigite um tecla para voltar ao principal");
    Console.ReadKey();
    Console.Clear();

    ExibirMenu();
}

void ExibirTituloDaOpcao(string titulo)
{
    int quantidadeDeLetras = titulo.Length;
    string asteriscos = string.Empty.PadLeft(quantidadeDeLetras, '*');
    Console.WriteLine(asteriscos);
    Console.WriteLine(titulo);
    Console.WriteLine(asteriscos + "\n");
}

void AvaliarUmaBanda()
{
    // Digitar qual banca deseja avaliar

    //Se a banda existir no dicionario >> atribuir uma nota
    //senão, volta para o menu principal

    Console.Clear();
    ExibirTituloDaOpcao("Avaliar uma banda");
    Console.Write("Digite o nome da banda que deseja avaliar: ");
    string nomeDaBanda = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeDaBanda))
    {
        Console.Write($"Qual a nota que você deseja dar para a banda {nomeDaBanda}? ");
        int nota = int.Parse(Console.ReadLine()!);
        bandasRegistradas[nomeDaBanda].Add(nota);
        Console.WriteLine($"\nA nota {nota} foi registrada com sucesso para a banda {nomeDaBanda}!");
        Thread.Sleep(2000);
        Console.Clear();


        ExibirMenu();
    }
    else
    {
        Console.WriteLine($"\nA banda {nomeDaBanda} não foi encontrada!");
        Console.WriteLine("Verifique se digitou o nome corretamente");
        Console.ReadKey();
        Console.Clear();
        ExibirMenu();
    }
}

// Foi adicionaro um ExibirTiTuloDaOpcao para colocar a mesma quantidade de asteriscos conforme o tamanho do titulo



//ExibirLogo();
ExibirMenu();
*/
#endregion
/*
#region SCREEN SOUND 02 - POO
Musica musica1 = new Musica();
musica1.Nome = "Numb";
musica1.Artista = "Linkin Park";
musica1.Duracao = 185;
musica1.Disponivel = true;
Console.WriteLine(musica1.Disponivel);

Console.WriteLine($"Nome: {musica1.Nome}");
Console.WriteLine($"Artista: {musica1.Artista}");

Musica musica2 = new Musica();
musica2.Nome = "In the End";
musica2.Artista = "Linkin Park";
musica2.Duracao = 210;
musica2.Disponivel = false;

Console.WriteLine($"Nome: {musica2.Nome}");
Console.WriteLine($"Artista: {musica2.Artista}");


musica1.ExibirFichaTecnica();
musica2.ExibirFichaTecnica();
#endregion
*/

#region SCREEN SOUND 03 - POO
Album albumDoQueen = new Album();
albumDoQueen.Nome = "A Night at the Opera";

Musica musica1 = new Musica();
musica1.Nome = "Bohemian Rhapsody";
musica1.Duracao = 213;

Musica musica2 = new Musica();
musica2.Nome = "We Will Rock You";
musica2.Duracao = 354;

albumDoQueen.AdicionarMusica(musica1);
albumDoQueen.AdicionarMusica(musica2);
//albumDoQueen.ExibirInformacoes();

Banda queen = new Banda();
queen.Nome = "Queen";
queen.AdicionarAlbum(queen);
queen.ExibirDiscografia();

#endregion