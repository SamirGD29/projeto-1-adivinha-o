
using System;

class Program
{
    static void Main()
    {
        int jogarNovamente = 1;

        while (jogarNovamente == 1)
        {
            Console.WriteLine("=== JOGO DE ADIVINHACAO ===");
            Console.WriteLine("Escolha a dificuldade:");
            Console.WriteLine("1 - Facil (1 a 10)");
            Console.WriteLine("2 - Medio (1 a 100)");
            Console.WriteLine("3 - Dificil (1 a 1000)");

            Console.Write("Opcao: ");
            int dificuldade = int.Parse(Console.ReadLine());

            int limite = 100;

            if (dificuldade == 1)
            {
                limite = 10;
            }
            else if (dificuldade == 2)
            {
                limite = 100;
            }
            else if (dificuldade == 3)
            {
                limite = 1000;
            }
            else
            {
                Console.WriteLine("Opcao invalida!");
                continue;
            }

            int secreto = Random.Shared.Next(1, limite + 1);

            int palpite = 0;
            int tentativas = 0;
            int maxTentativas = 10;

            Console.WriteLine("\nTente adivinhar o numero!");
            Console.WriteLine("Voce tem " + maxTentativas + " tentativas.");

            while (palpite != secreto && tentativas < maxTentativas)
            {
                Console.Write("\nSeu palpite: ");
                palpite = int.Parse(Console.ReadLine());

                tentativas++;

                if (palpite < secreto)
                {
                    Console.WriteLine("O numero e maior!");
                }
                else if (palpite > secreto)
                {
                    Console.WriteLine("O numero e menor!");
                }
                else
                {
                    Console.WriteLine("Parabens! Voce acertou!");
                    Console.WriteLine("Tentativas: " + tentativas);
                }
            }

            if (palpite != secreto)
            {
                Console.WriteLine("\nVoce perdeu!");
                Console.WriteLine("O numero secreto era: " + secreto);
            }

            Console.WriteLine("\nDeseja jogar novamente?");
            Console.WriteLine("1 - Sim");
            Console.WriteLine("2 - Nao");

            Console.Write("Opcao: ");
            jogarNovamente = int.Parse(Console.ReadLine());

            Console.WriteLine();
        }

        Console.WriteLine("Obrigado por jogar!");
    }
}