
namespace Exercicio3
{
    class Program
    {
        static void Main()
        {
            int opcao;
            int id = 1;
            string nome;
            string nacionalidade;

            // Variável para guardar um único artista
            Artista artista = null;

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
                        // Pedir os dados do artista
                        Console.Write("\nNome do artista: ");
                        nome = Console.ReadLine();

                        Console.Write("Nacionalidade: ");
                        nacionalidade = Console.ReadLine();

                        // Criar o objeto artista
                        artista = new Artista(id, nome, nacionalidade);

                        Console.WriteLine("\n--- Dados do Artista ---");
                        artista.Apresentar();

                        id++;
                        break;

                    case 2:
                        // Listar artista
                        Console.WriteLine("\n===== LISTA DE ARTISTAS =====");

                        if (artista == null)
                        {
                            Console.WriteLine("Não existem artistas registados.");
                        }
                        else
                        {
                            artista.Apresentar();
                        }
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida!");
                        break;
                }

            } while (opcao != 0);
        }
    }
}

