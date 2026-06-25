using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Motoboy_Pai
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao;
            int[] listaMoto = new int[10];
            int motoboy;
            int valor;

            Console.WriteLine("Olá, Bem-vindo ao sistema MarCUBer!\nOpção 1 = Valor da Entrega\nOpção 2 = Listar Faturamento\nOpção 3 = Listar Comissões\nOpção 4 = Motoboy em Destaque\nOpção 0 = Finalizar o dia");


            do
            {
                Console.Write("\nDigite a opção desejada: ");
                opcao = int.Parse(Console.ReadLine());

                if (opcao == 1)
                {
                    Console.Write("Digite o num do motoboy: ");
                    motoboy = int.Parse(Console.ReadLine());
                    Console.Write("Digite o valor da entrega: ");
                    valor = int.Parse(Console.ReadLine());

                    listaMoto[motoboy - 1] += valor;
                }else

                    if (opcao == 2)
                    {
                    for (int i = 0; i <=1; i++)
                    foreach (var moto in listaMoto)
                    {
                        Console.WriteLine($"Motoboy {i}: {moto}");
                    }
                }

            }
            while (opcao >= 0);

            Console.WriteLine("Fim do dia, até amanhã.");
        }
    }
}
