using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static Carro[] carros = new Carro[300];
        static Caminhao[] caminhoes = new Caminhao[200];
        static int carroCount = 0, caminhaoCount = 0;

        static void Main()
        {
            int opcao;
            do
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1 - Cadastro de Carro");
                Console.WriteLine("2 - Cadastro de Caminhão");
                Console.WriteLine("3 - Consultar por Placa");
                Console.WriteLine("4 - Consultar Caminhão por Modelo/Placa");
                Console.WriteLine("5 - Consultar Carro por Cor");
                Console.WriteLine("6 - Exibir todos os Carros");
                Console.WriteLine("7 - Exibir todos os Caminhões");
                Console.WriteLine("8 - Sair");
                Console.Write("Escolha uma opção: ");
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1: CadastrarCarro(); break;
                    case 2: CadastrarCaminhao(); break;
                    case 3: ConsultarPorPlaca(); break;
                    case 4: ConsultarCaminhao(); break;
                    case 5: ConsultarCarroPorCor(); break;
                    case 6: ExibirCarros(); break;
                    case 7: ExibirCaminhoes(); break;
                }
            } while (opcao != 8);
        }

        static void CadastrarCarro()
        {
            if (carroCount >= 300)
            {
                Console.WriteLine("Limite de carros atingido!");
                return;
            }
            Carro c = new Carro();
            Console.Write("Placa: "); c.Placa = Console.ReadLine();
            Console.Write("Modelo: "); c.Modelo = Console.ReadLine();
            Console.Write("Cor: "); c.Cor = Console.ReadLine();
            carros[carroCount++] = c;
        }

        static void CadastrarCaminhao()
        {
            if (caminhaoCount >= 200)
            {
                Console.WriteLine("Limite de caminhões atingido!");
                return;
            }
            Caminhao c = new Caminhao();
            Console.Write("Placa: "); c.Placa = Console.ReadLine();
            Console.Write("Modelo: "); c.Modelo = Console.ReadLine();
            Console.Write("Número de Eixos: "); c.Eixos = int.Parse(Console.ReadLine());
            caminhoes[caminhaoCount++] = c;
        }

        static void ConsultarPorPlaca()
        {
            Console.Write("Digite a placa: ");
            string placa = Console.ReadLine();
            foreach (var c in carros)
                if (c != null && c.Placa == placa) { c.ExibirDados(); return; }
            foreach (var c in caminhoes)
                if (c != null && c.Placa == placa) { c.ExibirDados(); return; }
            Console.WriteLine("Veículo não encontrado.");
        }

        static void ConsultarCaminhao()
        {
            Console.Write("Digite o modelo ou placa: ");
            string busca = Console.ReadLine();
            foreach (var c in caminhoes)
                if (c != null && (c.Modelo == busca || c.Placa == busca))
                    c.ExibirDados();
        }

        static void ConsultarCarroPorCor()
        {
            Console.Write("Digite a cor: ");
            string cor = Console.ReadLine();
            foreach (var c in carros)
                if (c != null && c.Cor.Equals(cor, StringComparison.OrdinalIgnoreCase))
                    c.ExibirDados();
        }

        static void ExibirCarros()
        {
            foreach (var c in carros)
                if (c != null) c.ExibirDados();
        }

        static void ExibirCaminhoes()
        {
            foreach (var c in caminhoes)
                if (c != null) c.ExibirDados();
        }
    }
}
