
using System;

class Program
{
    static void Main()
    {
        int jogarNovamente = 1;

        while (jogarNovamente == 1)
        {
            Console.WriteLine("=== JOGO DE ADIVINHAÇÃO ===");
            Console.WriteLine("Escolha a dificuldade:");
            Console.WriteLine("1 - Fácil (1 a 10)");
            Console.WriteLine("2 - Médio (1 a 100)");
            Console.WriteLine("3 - Difícil (1 a 1000)");

            Console.Write("Opção: ");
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
                Console.WriteLine("Opção inválida!");
                continue;
            }

            int secreto = Random.Shared.Next(1, limite + 1);

            int palpite = 0;
            int tentativas = 0;
            int maxTentativas = 10;

            Console.WriteLine("\nTente adivinhar o número!");
            Console.WriteLine("Você tem " + maxTentativas + " tentativas.");

            while (palpite != secreto && tentativas < maxTentativas)
            {
                Console.Write("\nSeu palpite: ");
                palpite = int.Parse(Console.ReadLine());

                tentativas++;

                if (palpite < secreto)
                {
                    Console.WriteLine("O número é maior!");
                }
                else if (palpite > secreto)
                {
                    Console.WriteLine("O número é menor!");
                }
                else
                {
                    Console.WriteLine("Parabéns! Você acertou!");
                    Console.WriteLine("Tentativas: " + tentativas);
                }
            }

            if (palpite != secreto)
            {
                Console.WriteLine("\nVocê perdeu!");
                Console.WriteLine("O número secreto era: " + secreto);
            }

            Console.WriteLine("\nDeseja jogar novamente?");
            Console.WriteLine("1 - Sim");
            Console.WriteLine("2 - Nao");

            Console.Write("Opção: ");
            jogarNovamente = int.Parse(Console.ReadLine());

            Console.WriteLine();
        }

        Console.WriteLine("Obrigado por jogar!");
    }
}
