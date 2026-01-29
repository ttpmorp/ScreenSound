class Banda
{
    private List<Album> albuns = new List<Album>();
    public string Nome { get; set; }

    public void AdicionarAlbum(Album album)
    {
        albuns.Add(album);
    }
    public void ExibirDiscografia()
    {
        Console.WriteLine($"Discografia da banda {Nome}:");
        foreach (Album album in albuns)
        {
            //album.ExibirInformacoes();
            Console.WriteLine($"Album: {album.Nome} ({album.DuracaoTotal} minutos)\n");
        }
    }

}

