
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Loja_De_Produtos
{
    class Program
    {       

        enum Menu {VerProdutos = 1, ComprarProduto, VerCarinho, FinalizarCompra, Sair }

        static string[] produtos = { "Arroz", "Feijão", "Macarrão" };
        
        static double[] precos = { 10.00, 8.00, 5.00 };

        static int[] estoque = { 100, 50, 200 };

        static int[] carrinho = { 0, 0, 0 }; // quantidade comprada de cada produto

        static void Main(string[] args)
        {
            bool escolheuSair = false;

            while (!escolheuSair)
            {
                Console.WriteLine("Seja bem-vindo à loja de produtos!");
                Console.WriteLine("Selecione uma opção:");
                Console.WriteLine("1-Ver produtos\n2-Comprar produto\n3-Ver carrinho\n4-Finalizar compra\n5-Sair");

                Menu opcao = (Menu)int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case Menu.VerProdutos:
                        VerProdutos();
                        break;

                    case Menu.ComprarProduto:
                        ComprarProduto();
                        break;

                    case Menu.FinalizarCompra:
                        FinalizarCompra();
                        break;

                    case Menu.VerCarinho:
                        VerCarrinho();
                        break;

                    case Menu.Sair:
                        escolheuSair = true;
                        break;
                }
            }

        }
            static void VerProdutos()
            {
                Console.WriteLine("Produtos disponíveis");

                for (int i = 0; i < produtos.Length; i++)
                {
                    Console.WriteLine($"{i + 1} - {produtos[i]} - {precos[i]:C} - Estoque: {estoque[i]}");
                }
            Console.WriteLine("\nAperte ENTER para voltar ao menu");
            Console.ReadLine();
            Console.Clear(); // limpa a tela antes de mostrar o menu
        }

            static void ComprarProduto()
            {
                Console.WriteLine("Digite o número do produto que deseja comprar:");
                int numeroProduto = int.Parse(Console.ReadLine()) - 1;
                if (numeroProduto >= 0 && numeroProduto < produtos.Length)
                {
                    Console.WriteLine($"Quantas unidades de {produtos[numeroProduto]} você deseja comprar?");
                    int quantidade = int.Parse(Console.ReadLine());
                    if (quantidade > 0 && quantidade <= estoque[numeroProduto])
                    {
                        double valorTotal = quantidade * precos[numeroProduto];
                        Console.WriteLine($"Você comprou {quantidade} unidades de {produtos[numeroProduto]} por R${valorTotal}");
                        estoque[numeroProduto] -= quantidade;
                        carrinho[numeroProduto] += quantidade;
                }
                    else
                    {
                        Console.WriteLine("Quantidade inválida ou estoque insuficiente.");
                    }
                }
                else
                {
                    Console.WriteLine("Número do produto inválido.");
                }
            Console.WriteLine("\nAperte ENTER para voltar ao menu");
            Console.ReadLine();
            Console.Clear(); // limpa a tela antes de mostrar o menu
        }
            
            static void VerCarrinho()
            {
                Console.WriteLine("Carrinho de compras:");

                for (int i = 0; i < produtos.Length; i++)
                {
                    if (carrinho[i] > 0)
                    {
                        Console.WriteLine($"{produtos[i]} - Quantidade: {carrinho[i]} - Total: {carrinho[i] * precos[i]:C}");
                }
            }
            Console.WriteLine("\nAperte ENTER para voltar ao menu");
            Console.ReadLine();
            Console.Clear(); // limpa a tela antes de mostrar o menu
        }
            static void FinalizarCompra()
            {
                bool carrinhoVazio = true;

                for(int i = 0; i < carrinho.Length; i++)
                    {
                if (carrinho[i] > 0)
                    {
                    carrinhoVazio = false;
               
                    }
                }
                if (carrinhoVazio)
                {
                    Console.WriteLine("Seu carrinho está vazio!");
                    return;
                }


            double total = 0;
                
                for (int i = 0; i < produtos.Length; i++)
                {
                    if (carrinho[i] > 0)
                    {
                        total += carrinho[i] * precos[i];
                        carrinho[i] = 0; // Limpa o carrinho após finalizar a compra
                }
            }
            Console.WriteLine($"Total: {total:C}");
            Console.WriteLine("Compra finalizada! Obrigado!");

            Console.WriteLine("\nAperte ENTER para voltar ao menu");
            Console.ReadLine();
            Console.Clear(); // limpa a tela antes de mostrar o menu
        }

        static void Sair()
        {
            Console.WriteLine("Obrigado por visitar nossa loja! Até a próxima.");
        }
    }
        }

     