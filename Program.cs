﻿using System;
namespace Fazenda;
{
    class Program
    {
        static void addGado(List<Fazenda>listaGados)
        {
            Eletro novoGado = new Fazenda();
            Console.Write("Entre com o codigo:");
            novoGado.codigo = int.Parse ( Console.ReadLine());
            Console.Write("Entre com os leites:");
            novoGado.leites = int.Parse ( Console.ReadLine());
            Console.Write("Entre com o mes:");
            novoGado.mesNasc = Console.ReadLine();
            Console.Write("Entre com o ano:");
            novoGado.anoNasc = int.Parse ( Console.ReadLine());
            listaGados.Add(novoGado);
        }

        static void mostrarGados(List<Fazenda> listaGados)
        {
            foreach (Fazenda f in listaGados)
            {
                Console.WriteLine("Codigo: " + f.codigo);
                Console.WriteLine("Leites: " + f.leites);
                Console.WriteLine("Alimentos"+f.alim);
                Console.WriteLine("Mes"+f.mesNasc);
                Console.WriteLine("Ano"+f.anoNasc);

                Console.WriteLine("-----------------------------");
            }
        }

        static void salvarEletros(List<Fazenda> listaGados)
        {
            using (StreamWriter sw = new StreamWriter("gados.txt"));
            {
                foreach (Fazenda f in listaGados)
                {
                    sw.WriteLine(e.nome + ";" + f.codigo + ";" + f.leite+";"+f.alim+";"+f.mesNasc+";"+f.anoNasc);
                }
            }
        }

        static void carregarGados(List<Fazenda> listaGados)
        {
            if (File.Exists("eletros.txt"))
            {
                using (StreamReader sr = new StreamReader("eletros.txt"))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        string[] parts = line.Split(';');
                        Console.WriteLine(parts.Length);
                        Fazenda f = new Fazenda();
                        f.codigo = parts[0];
                        f.leites = int.Parse(parts[1]);
                        f.alim = int.Parse(parts[2]);
                        f.mesNasc= (parts[3]);
                        f.anoNasc =int.Parse (parts[4]);
                        listaGados.Add(f);
                    }
                }
            }
        }

        static int menu()
        {
            Console.WriteLine("1 - Adicionar Eletrodomestico");
            Console.WriteLine("2 - Mostrar Eletrodomesticos");
            Console.WriteLine("3 - Buscar pelo nome");
            Console.WriteLine("4 - Calcular Consumo diário e mensal");
            Console.WriteLine("5 - Calcular Custo total por eletrodomestico");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opcao: ");
            return int.Parse(Console.ReadLine());
        }

        static void Main()
        {
            List<Fazenda> listaGados = new List<Fazenda>();
            carregarGados(listaGados);
            int opcao;
            do
            {
                opcao = menu();
                switch (opcao)
                {
                    case 1:
                        addGado(listaGados);
                        break;
                    case 2:
                        mostrarGados(listaGados);
                        break;
                    case 0: Console.WriteLine("Saindo...");
                        salvarEletros(listaGados);
                        break;    
                }


                Console.ReadKey();
                Console.Clear();
            } while (opcao != 0);
        }

    }
}