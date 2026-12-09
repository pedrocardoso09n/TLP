namespace Exercicio4
{
    class Program
    {
        static void Main()
        {
            int opcao;
            int id = 1;
            string nome;
            string nacionalidade;

            //Criar a lista do ciclo para não ser apagada a cada repetição
            List<Artista> artistas = new List<Artista>();

            do
            {
                // Apresentar o menu
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("0 - Sair do programa");
                Console.WriteLine("1 - Criar artista");
                Console.WriteLine("2 - Listar todos os artistas");

                Console.Write("Escolha uma opção: ");
                opcao = Convert.ToInt32(Console.ReadLine());

                switch (opcao)
                {
                    case 0:
                        Console.WriteLine("\nA terminar o programa...");
                        break;

                    case 1:
                        Console.Write("Nome: ");
                        nome = Console.ReadLine();

                        Console.Write("Nacionalidade: ");
                        nacionalidade = Console.ReadLine();

                        // Criar o objeto artista primeiro
                        Artista artista = new Artista(id, nome, nacionalidade);

                        // 2. Adicionar à lista DEPOIS de o artista estar criado
                        artistas.Add(artista);

                        Console.WriteLine("\n--- Dados do Artista ---");
                        artista.Apresentar();

                        id++;
                        break;

                    case 2:
                        // Listar artista
                        Console.WriteLine("\n===== LISTA DE ARTISTAS =====");

                        if (artistas.Count == 0)
                        {
                            Console.WriteLine("Não existem artistas registados.");
                        }
                        else
                        {
                            foreach (Artista a in artistas)
                            {
                                //a.Apresentar();
                                Console.WriteLine(a.Nome);
                                Console.WriteLine(a.Nacionalidade);
                                Console.WriteLine("-------------------");
                            }
                        }
                        break;
                }

            } while (opcao != 0);
        }
    }
}