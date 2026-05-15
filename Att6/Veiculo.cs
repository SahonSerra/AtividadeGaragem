using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Veiculo
    {
        public string Placa { get; set; }
        public string Modelo { get; set; }

        public virtual void ExibirDados()
        {
            Console.WriteLine($"Placa: {Placa}, Modelo: {Modelo}");
        }
    }
}
