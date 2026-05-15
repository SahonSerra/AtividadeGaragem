using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Carro : Veiculo
    {
        public string Cor { get; set; }

        public override void ExibirDados()
        {
            Console.WriteLine($"Carro - Placa: {Placa}, Modelo: {Modelo}, Cor: {Cor}");
        }
    }
}
