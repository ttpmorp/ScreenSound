class Album
{
    private List<Musica> musicas = new List<Musica>();
    public string Nome { get; set; }
    
    public int DuracaoTotal { get; set; }
    public string AdicionarMusica (Musica musica)
    {
        musicas.Add(musica);
        return $"A música {musica.Nome} foi adicionada ao álbum {Nome}";
    }
}