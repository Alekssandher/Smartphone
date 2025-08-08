namespace DesafioPOO.Models
{
    public abstract class Smartphone
    {
        public string Numero { get; set; }
        // TODO: Implementar as propriedades faltantes de acordo com o diagrama
        public string Imei { get; private init; }
        public int Memoria { get; init; }
        public string Modelo { get; init; }
        public Smartphone(string numero, int memoria, string modelo)
        {
            Numero = numero;
            Imei = GerarImei();
            Memoria = memoria;
            Modelo = modelo;
        }

        private string GerarImei()
        {
            Random random = new Random();
            string imei = "";

            for (int i = 0; i < 15; i++)
            {
                imei += random.Next(0, 10);
            }

            return imei;
        }

        public void MostrarInformacoes()
        {
            Console.WriteLine($"\n📱 Informações do Smartphone:");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Número: {Numero}");
            Console.WriteLine($"Memória: {Memoria} GB");
            Console.WriteLine($"IMEI: {Imei}");
        }

        public static void Ligar()
        {
            for (int i = 0; i < 5; i++)
            {
                Thread.Sleep(500);
                Console.Write(".");
            }

            Console.WriteLine("\n📞 Ninguém atendeu.");
            Console.ReadKey();
            Console.Clear();
        }

        public void ReceberLigacao()
        {
            Console.Write("Recebendo ligação");

            for (int i = 0; i < 5; i++)
            {
                Thread.Sleep(500);
                Console.Write(".");
            }

            Console.WriteLine("\n📵 A chamada caiu.");
            Console.ReadKey();
            Console.Clear();
        }

        public abstract void InstalarAplicativo(string nomeApp);

       
    }
}