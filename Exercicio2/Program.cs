
namespace Exercicio2
{
    internal class Program
    //Testar a Classe Artista
    {
        static void Main()
        {
            Artista artista1 = new Artista(1, "Agatha", "Portuguesa");
            artista1.Apresentar();

           // Introduz +2 Artistas 
            Artista artista2 = new Artista(2, "Jorge George", "Americano");
            artista2.Apresentar();

            Artista artista3 = new Artista(3, "Catano", "Arábe");
            artista3.Apresentar();

            Console.ReadKey();
        }
    }
}

