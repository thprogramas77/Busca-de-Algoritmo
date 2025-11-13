using System;

public class Busca
{
    public static void Main(string[] args)
    {
        int[] vetorNumeros = new int[] { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };

        Console.WriteLine("Insira o número que você deseja encontrar:");
        string entrada = Console.ReadLine();
        
        if (!int.TryParse(entrada, out int numeroPesquisado))
        {
            Console.WriteLine("Entrada inválida.");
            return;
        }

        int posicaoEncontrada = -1;

        for (int i = 0; i < vetorNumeros.Length; i++)
        {
            if (vetorNumeros[i] == numeroPesquisado)
            {
                posicaoEncontrada = i;
                break;
            }
        }

        if (posicaoEncontrada != -1)
        {
            int posicaoUsuario = posicaoEncontrada + 1; 
            Console.WriteLine($"O número foi encontrado. Ele está na posição {posicaoUsuario}.");
        }
        else
        {
            Console.WriteLine("O Número não foi encontrado.");
        }
    }
}