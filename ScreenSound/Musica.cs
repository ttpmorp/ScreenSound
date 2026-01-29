using System.Reflection.Metadata.Ecma335;

class Musica
{
    public string Nome { get; set; }
    public string Artista { get; set; }
    public int Duracao { get; set; }
    public bool Disponivel { get; set; }

    public string DesccricaoResumida => $"A música {Nome} pertene a banda {Artista}";

    public void ExibirFichaTecnica()
    {
        Console.WriteLine($"Nome da música: {Nome}");
        Console.WriteLine($"Artista: {Artista}");
        Console.WriteLine($"Duração: {Duracao} segundos");
        
        
        if (Disponivel)
        {
            Console.WriteLine("Disponível no seu plano.");
        }
        else
        {
            Console.WriteLine("Adquira o plano Plus+");
        }

    }

}
