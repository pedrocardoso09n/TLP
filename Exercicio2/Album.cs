namespace Exercicio2
{
    internal class Album
    {
        // Atributos privados
        private string titulo;
        private string artista;
        private int anoLancamento;
        //private double duracao;
        private double duracao;

        // Construtor
        public Album (string titulo, string artista, int anoLancamento, double duracao)
        {
            this.titulo = titulo;
            this.artista = artista;
            this.anoLancamento = anoLancamento;
            this.duracao = duracao;
        }

        // Propriedades
        public string Titulo
        {
            get { return titulo; }
            set { titulo = value; }
        }
        public string Artista
        {
            get { return artista; }
            set { artista = value; }
        }
        public int AnoLancamento
        {
            get { return anoLancamento; }
            set { anoLancamento = value; }
        }
        public double Duracao
        {
            get { return duracao; }
            set { duracao = value; }
        }

        // Método
        public void Apresentar()
        {
            Console.WriteLine("Título: " + titulo);
            Console.WriteLine("Artista: " + artista);
            Console.WriteLine("Ano de Lançamento: " + anoLancamento);
            Console.WriteLine("duração: " + duracao);
        }
    }
}
