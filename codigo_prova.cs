using System;
using System.Collections.Generic;
using System.Linq; // Adicionamos este para facilitar a contagem de veículos

namespace SistemaDeAluguel
{
    // Classe base abstrata Veiculo (SEU CÓDIGO - NÃO PRECISA MUDAR)
    public abstract class Veiculo
    {
        public string Placa { get; set; }
        public int Ano { get; set; }

        public Veiculo(string placa, int ano)
        {
            Placa = placa;
            Ano = ano;
        }

        public abstract double Alugar();
    }

    // Classe Onibus que herda de Veiculo (SEU CÓDIGO - NÃO PRECISA MUDAR)
    public class Onibus : Veiculo
    {
        public int Assentos { get; set; }

        public Onibus(string placa, int ano, int assentos) : base(placa, ano)
        {
            Assentos = assentos;
        }

        public override double Alugar()
        {
            int anoAtual = DateTime.Now.Year;
            double aluguel = (30.0 * Assentos) - (anoAtual - Ano) * 70.0;
            return aluguel;
        }
    }

    // Classe Caminhao que herda de Veiculo (SEU CÓDIGO - NÃO PRECISA MUDAR)
    public class Caminhao : Veiculo
    {
        public int Eixos { get; set; }

        public Caminhao(string placa, int ano, int eixos) : base(placa, ano)
        {
            Eixos = eixos;
        }

        public override double Alugar()
        {
            int anoAtual = DateTime.Now.Year;
            double aluguel = (300.0 * Eixos) - (anoAtual - Ano) * 50.0;
            return aluguel;
        }
    }

    // Classe principal do programa
    class Program
    {
        // =================================================================
        // MÉTODO MAIN MODIFICADO PARA SER INTERATIVO
        // =================================================================
        static void Main(string[] args)
        {
            List<Veiculo> frota = new List<Veiculo>();
            Console.WriteLine("================================================");
            Console.WriteLine("   CADASTRO DE VEÍCULOS PARA ALUGUEL DIÁRIO");
            Console.WriteLine("================================================");
            Console.WriteLine("É necessário cadastrar pelo menos 2 ônibus e 2 caminhões.");

            while (true)
            {
                Console.WriteLine("\nEscolha o tipo de veículo para cadastrar:");
                Console.WriteLine("1 - Ônibus");
                Console.WriteLine("2 - Caminhão");
                Console.WriteLine("0 - Finalizar Cadastro e Gerar Relatório");
                Console.Write("Opção: ");

                string opcao = Console.ReadLine();

                if (opcao == "1")
                {
                    // Cadastrar Ônibus
                    Console.Write("Digite a Placa: ");
                    string placa = Console.ReadLine();
                    Console.Write("Digite o Ano: ");
                    int ano = int.Parse(Console.ReadLine());
                    Console.Write("Digite a quantidade de Assentos: ");
                    int assentos = int.Parse(Console.ReadLine());

                    frota.Add(new Onibus(placa, ano, assentos));
                    Console.WriteLine("--> Ônibus cadastrado com sucesso!");
                }
                else if (opcao == "2")
                {
                    // Cadastrar Caminhão
                    Console.Write("Digite a Placa: ");
                    string placa = Console.ReadLine();
                    Console.Write("Digite o Ano: ");
                    int ano = int.Parse(Console.ReadLine());
                    Console.Write("Digite a quantidade de Eixos: ");
                    int eixos = int.Parse(Console.ReadLine());

                    frota.Add(new Caminhao(placa, ano, eixos));
                    Console.WriteLine("--> Caminhão cadastrado com sucesso!");
                }
                else if (opcao == "0")
                {
                    // Finalizar e validar
                    int totalOnibus = frota.OfType<Onibus>().Count();
                    int totalCaminhoes = frota.OfType<Caminhao>().Count();

                    if (totalOnibus >= 2 && totalCaminhoes >= 2)
                    {
                        break; // Sai do loop e gera o relatório
                    }
                    else
                    {
                        Console.WriteLine("\nATENÇÃO: Você precisa cadastrar pelo menos 2 ônibus e 2 caminhões.");
                        Console.WriteLine($"Atualmente você tem {totalOnibus} ônibus e {totalCaminhoes} caminhões.");
                        Console.WriteLine("Continue cadastrando...");
                    }
                }
                else
                {
                    Console.WriteLine("Opção inválida. Tente novamente.");
                }
            }

            // Gera o relatório final com os dados que o usuário inseriu
            GerarRelatorioAluguel(frota);
        }

        // MÉTODO PARA GERAR RELATÓRIO (SEU CÓDIGO - NÃO PRECISA MUDAR)
        static void GerarRelatorioAluguel(List<Veiculo> frota)
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("   RELATÓRIO DE ALUGUEL DIÁRIO");
            Console.WriteLine("================================");

            foreach (var veiculo in frota)
            {
                double valorAluguel = veiculo.Alugar();
                string tipo = veiculo.GetType().Name;

                Console.WriteLine($"Tipo: {tipo}");
                Console.WriteLine($"Placa: {veiculo.Placa}");
                Console.WriteLine($"Ano: {veiculo.Ano}");

                if (veiculo is Onibus onibus)
                {
                    Console.WriteLine($"Assentos: {onibus.Assentos}");
                }
                else if (veiculo is Caminhao caminhao)
                {
                    Console.WriteLine($"Eixos: {caminhao.Eixos}");
                }

                Console.WriteLine($"Valor do Aluguel Diário: R$ {valorAluguel:F2}");
                Console.WriteLine("--------------------------------");
            }
        }
    }
}