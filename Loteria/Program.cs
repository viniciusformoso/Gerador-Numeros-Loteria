// GERADOR DE NUMEROS DE LOTERIA

// Pergunta qual loteria quer apostar
void ExibirOpcoes()
{
    Console.WriteLine("******************************");
    Console.WriteLine("GERADOR DE NUMEROS DE LOTERIA");
    Console.WriteLine("******************************\n");
    Console.WriteLine("Qual das loterias voce gostaria de apostar?");
    Console.WriteLine(" 1 - Mega Sena\n 2 - Quina\n 3 - Lotofacil\n");
    Console.Write("Digite sua opção: ");
    string opcao = Console.ReadLine()!;
    int opcaoNumero = int.Parse(opcao);
    
 // Switch case selecionando a loteria
    switch (opcaoNumero)
    {
        case 1:
            Console.WriteLine("\nGerador de números da Mega Sena!");
            Console.WriteLine("Esses são os numeros que voce deve apostar na Mega Sena: ");
            Random random = new Random();
            HashSet<int> numerosMegaSena = new HashSet<int>();
            while (numerosMegaSena.Count < 6)
            {
                int numeroAleatorio = random.Next(1, 61);
                numerosMegaSena.Add(numeroAleatorio);
            }
            foreach(int  numero in numerosMegaSena.OrderBy(n => n))
            {
                Console.WriteLine(numero);
            }
            Console.ReadKey();
            Console.Clear();
            ExibirOpcoes();
            break;

        case 2:
            Console.WriteLine("\nGerador de numeros da Quina!");
            Console.WriteLine("Esses são os números que você deve apostar na Quina: ");
            random = new Random();
            HashSet<int> numerosQuina = new HashSet<int>();
            while (numerosQuina.Count < 15)
            {
                int numeroAleatorio = random.Next(1, 81);
                numerosQuina.Add(numeroAleatorio);
            }
            foreach (int numero in numerosQuina.OrderBy(n => n))
            {
                Console.WriteLine(numero);
            }
            Console.ReadKey();
            Console.Clear();
            ExibirOpcoes();
            break;

        case 3:
            Console.WriteLine("\nGerador de numeros da Lotofacil!");
            Console.WriteLine("Esses são os números que você deve apostar na Lotofacil: ");
            random = new Random();
            HashSet<int> numerosLotaFacil = new HashSet<int>();
            while (numerosLotaFacil.Count < 18)
            {
                int numeroAleatorio = random.Next(1, 26);
                numerosLotaFacil.Add(numeroAleatorio);
            }
            foreach(int numero in numerosLotaFacil.OrderBy(n => n))
            {
                Console.WriteLine(numero); 
            }
            Console.ReadKey();
            Console.Clear();
            ExibirOpcoes();
            break;

    }
};

ExibirOpcoes();