using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Caminhao : Veiculo
    {
        public int Eixos { get; set; }

        public override void ExibirDados()
        {
            Console.WriteLine($"Caminhão - Placa: {Placa}, Modelo: {Modelo}, Eixos: {Eixos}");
        }
    }
}
