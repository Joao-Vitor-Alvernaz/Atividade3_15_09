using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade3_15_09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Exercicio3();
        }

        public static void Exercicio1()
        {
            int tamanho = 15;
            /*
            int[] vetorA = GerarNumeros(tamanho);
            int[] vetorB = GerarNumeros(tamanho);
            int[] vetorC = GerarNumeros(tamanho*2);
            */

            int[] vetorA = new int[tamanho];
            int[] vetorB = new int[tamanho];
            int[] vetorC = new int[tamanho*2];

            Random rand = new Random();

            Console.WriteLine("Lãço único para preencher os dois Vetores...");
            for(int i = 0; i < tamanho*2; i++)
            {
                if(i < tamanho)
                {
                    vetorA[i] = rand.Next(1, 50);
                    Console.WriteLine($"O Vetor A na posição {i} é {vetorA[i]}");
                }
                else
                {
                    int util = i - tamanho;
                    vetorB[util] = rand.Next(1, 50);
                    Console.WriteLine($"O Vetor B na posição {util} é {vetorB[util]}");
                }
            }

            for (int i = 0; i < tamanho * 2; i++)
            {
                if (i < tamanho)
                {
                    vetorC[i] = vetorA[i];
                }
                else
                {
                    int util = i - tamanho;
                    vetorC[i] = vetorB[util];
                }

                Console.WriteLine($"Vetor C na posição {i} é {vetorC[i]}");
            }

        }

        public static void Exercicio2()
        {
            int tamanho = 20;
            int[] vetorA = new int[tamanho];

            vetorA = GerarNumeros_Rand(tamanho, 1, 100);
            ImprimirVetor(vetorA);

            Console.WriteLine("Invertendo a posição do vetor");
            int j = tamanho - 1;
            for(int i = 0;i < tamanho / 2; i++)
            {
                int temp = vetorA[i];
                vetorA[i] = vetorA[j];
                vetorA[j] = temp;
                j--;
            }

            ImprimirVetor(vetorA);

        }

        public static void Exercicio3()
        {
            int tamanho = 100;
            int[] vetorA = new int[tamanho];
            vetorA = GerarNumeros_Rand(tamanho,1,100);
            for(int i = 0; i < tamanho - 1;)
            {
                if (vetorA[i] > vetorA[i + 1] )
                {
                    int temp = vetorA[i];
                    vetorA[i] = vetorA[i+1];
                    vetorA[i+1] = temp;

                    if (i >= 1)
                    {
                        i--;
                    }
                }
                else
                {
                    i++;
                }
            }

            ImprimirVetor(vetorA);
        }

        public static int[] GerarNumeros(int tamanho)
        {
            int[] vetor = new int[tamanho];
            Console.WriteLine("\nPreencha o vetor\n");
            for(int i = 0; i < tamanho; i++)
            {
                Console.Write($"Digite o valor da {i+1}º posição: ");
                vetor[i] = Convert.ToInt32(Console.ReadLine());
            }

            return vetor;
        }

        public static int[] GerarNumeros_Rand(int tamanho,int min,int max)
        {
            int[] vetor = new int[tamanho];
            Random rand = new Random();
            for (int i = 0; i < tamanho; i++)
            {
                vetor[i] = rand.Next(min, max);
            }

            return vetor;
        }

        public static void ImprimirVetor(int[] vetor)
        {
            int i = 1;
            foreach(int item in vetor)
            {
                Console.WriteLine($"O valor da posição {i} é: {item}");
                i++;
            }
        }
    }
}
