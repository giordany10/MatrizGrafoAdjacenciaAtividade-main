using System;
namespace MatrizGrafo
{
    class Program
    {
        static void imprimirMatriz(int[,] matriz)
        {
            int tamanho = matriz.GetLength(0);
            for (int i = 0; i < tamanho; i++)
            {
                for (int j = 0; j < tamanho; j++)
                {
                    System.Console.Write(matriz[i, j] + " ");
                }
                System.Console.WriteLine();
            }
        }
        static int menu()
        {
            Console.WriteLine("Menu de Opções:");
            Console.WriteLine("1.adicionar aresta");
            Console.WriteLine("2.remover aresta");
            Console.WriteLine("3.mostrar matriz");
            Console.WriteLine("4.verificar propriedade");
            Console.WriteLine("5.matriz R infinito");
            Console.WriteLine("6.matriz conectividade");
            Console.WriteLine("0. Sair");
            Console.Write("Escolha uma opção: ");
            int opcao = int.Parse(Console.ReadLine());
            return opcao;
        }
        static void Main(string[] args)
        {
            Grafo meuGrafo = new Grafo(10);
            meuGrafo.carregarMatrizDeArquivo("Felippe.txt");
            int opcao=0;
            do
            {
                opcao = menu();
                switch (opcao)
                {
                    case 1:
                        System.Console.WriteLine("Digite a origem:");
                    int origem=int.Parse(Console.ReadLine());
                    System.Console.WriteLine("Digite o destino:");
                    int destino=int.Parse(Console.ReadLine());
                    meuGrafo.adicionarAresta(origem,destino);
                                  break;
                        
                    case 2:
                       System.Console.WriteLine("Digite a origem:");
                    int origemR=int.Parse(Console.ReadLine());
                    System.Console.WriteLine("Digite o destino:");
                    destino=int.Parse(Console.ReadLine());
                    meuGrafo.removerAresta(origemR,destino);
                       
                        break;
                        
                    case 3:
                        meuGrafo.mostrarMatriz();
                        break;
                    case 4:
                        if(meuGrafo.eReflexiva())
                        System.Console.WriteLine("O grafo é reflexivo");
                    else
                        System.Console.WriteLine("O grafo não é reflexivo");
                    
                    if(meuGrafo.eSimetrica())
                        System.Console.WriteLine("O grafo é simétrico");
                    else
                        System.Console.WriteLine("O grafo não é simétrico");
                    break;
                    case 5:
                        int[,] matrizRInfinito = meuGrafo.obterRInfinito();
                    imprimirMatriz(matrizRInfinito); 
                        break;
                    case 6:
                        int[,] matrizConectividade = meuGrafo.obterMatrizConexividade();
                    imprimirMatriz(matrizConectividade);
                        break;
                    case 0:
                        Console.WriteLine("Saindo...");
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
                Console.ReadLine();
                Console.Clear();
            }while (opcao != 0);
        }
    }
}
