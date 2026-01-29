class Album
{
    private List<Musica> musicas = new List<Musica>();
    public string Nome { get; set; }
    
    public int DuracaoTotal => musicas.Sum(m => m.Duracao);

    public string AdicionarMusica (Musica musica)
    {
        musicas.Add(musica);
        return $"A música {musica.Nome} foi adicionada ao álbum {Nome}";
    }

    public void ExibirInformacoes()
    {
        Console.WriteLine("LISTA DE MUSICA DO ÁLBUM:");
        Console.WriteLine($"Nome do álbum: {Nome}");
        Console.WriteLine($"Duração total: {DuracaoTotal} minutos");
        Console.WriteLine("Músicas:");
        foreach (Musica musica in musicas)
        {
            Console.WriteLine($"- {musica.Nome} ({musica.Duracao} minutos)");
        }
        Console.WriteLine($"\nPara ouvir a música, selecione o álbum e a música desejada.");
    }
}