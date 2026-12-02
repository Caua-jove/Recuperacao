using System;
using System.Collections.Generic;

namespace ControleEstoque
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Produto> produtos = new List<Produto>();
            bool executando = true;

            while (executando)
            {
                Console.Clear();
                Console.WriteLine("⊹₊˚‧︵‿₊୨ᰔ୧₊‿︵‧˚₊⊹\n I CONTROLE DE ESTOQUE I\n ⊹₊˚‧︵‿₊୨ᰔ୧₊‿︵‧˚₊⊹");
                Console.WriteLine("Digite:");
                Console.WriteLine("1. para adicionar estoque");
                Console.WriteLine("2. para remover estoque");
                Console.WriteLine("3. para listar produtos");
                Console.WriteLine("0. para sair");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Nome: ");
                        string nome = Console.ReadLine();

                        Console.Write("Preço: ");
                        double preco = double.Parse(Console.ReadLine());

                        Console.Write("Quantidade a adicionar: ");
                        int quantidade = int.Parse(Console.ReadLine());

                        Produto produto = new Produto(nome, preco, quantidade);
                        produtos.Add(produto);
                        Console.WriteLine("Pressione Enter");;
                        Console.ReadLine();
                        break;

                    case "2":
                        Console.Write("Nome do produto a remover: ");
                        string nomeRemover = Console.ReadLine();

                        Produto produtoRemover = produtos.Find(p => p.Nome == nomeRemover);
                        if (produtoRemover != null)
                        {
                            Console.Write("Quantidade a remover: ");
                            int quantidadeRemover = int.Parse(Console.ReadLine());
                            produtoRemover.RemoverEstoque(quantidadeRemover);
                            Console.WriteLine("Pressione Enter");;
                            Console.ReadLine();
                        }
                        else
                        {
                            Console.WriteLine("Produto não encontrado.");
                            Console.WriteLine("Pressione Enter");;
                            Console.ReadLine();
                        }
                        break;
                    
                    case "3":
                        Console.WriteLine("Produtos em estoque:");
                        foreach (var p in produtos)
                        {
                            Console.WriteLine($"Nome: {p.Nome}, Preço: {p.Preco}, Quantidade: {p.Quantidade}");
                        }
                        Console.WriteLine(" ");;
                        Console.WriteLine("Pressione Enter");;
                        Console.ReadLine();
                        break;

                    case "0":
                        executando = false;
                        break;

                    default:
                        Console.WriteLine("ERRO");
                        Console.WriteLine("Pressione Enter");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}