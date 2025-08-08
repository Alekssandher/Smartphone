using DesafioPOO.Models;


class Program
{
    static void Main(string[] args)
    {
        Smartphone celular = null;

        while (true)
        {
            Console.WriteLine("\n=== MENU SMARTPHONE ===");
            Console.WriteLine("1. Criar iPhone");
            Console.WriteLine("2. Criar Nokia");
            Console.WriteLine("3. Ver informações do celular");
            Console.WriteLine("4. Instalar aplicativo");
            Console.WriteLine("5. Fazer ligação");
            Console.WriteLine("6. Receber ligação");
            Console.WriteLine("0. Sair");
            Console.Write("Escolha uma opção: ");
            
            string opcao = Console.ReadLine()?.Trim();

            switch (opcao)
            {
                case "1":
                case "2":
                    Console.Write("Digite o número: ");
                    string numero = Console.ReadLine();

                    Console.Write("Digite a memória (em GB): ");
                    int memoria = int.Parse(Console.ReadLine());

                    Console.Write("Digite o modelo: ");
                    string modelo = Console.ReadLine();

                    if (opcao == "1")
                    {
                        celular = new Iphone(numero, memoria, modelo);
                        Console.WriteLine("✅ iPhone criado com sucesso!");
                    }
                    else
                    {
                        celular = new Nokia(numero, memoria, modelo);
                        Console.WriteLine("✅ Nokia criado com sucesso!");
                    }
                    break;

                case "3":
                    if (celular != null)
                    {
                        celular.MostrarInformacoes();
                        Console.ReadKey();
                    }
                    else
                        Console.WriteLine("⚠️ Nenhum celular foi criado ainda.");
                    break;

                case "4":
                    if (celular != null)
                    {
                        Console.Write("Digite o nome do aplicativo: ");
                        string app = Console.ReadLine();
                        celular.InstalarAplicativo(app);
                        Console.ReadKey();
                        Console.Clear();
                    }
                    else
                        Console.WriteLine("⚠️ Crie um celular primeiro.");
                    break;

                case "5":
                    if (celular != null)
                        Smartphone.Ligar();
                    else
                        Console.WriteLine("⚠️ Crie um celular primeiro.");
                    break;

                case "6":
                    if (celular != null)
                        celular.ReceberLigacao();
                    else
                        Console.WriteLine("⚠️ Crie um celular primeiro.");
                    break;

                case "0":
                    Console.WriteLine("👋 Encerrando o programa...");
                    return;

                default:
                    Console.WriteLine("❌ Opção inválida. Tente novamente.");
                    break;
            }
        }
    }
}
