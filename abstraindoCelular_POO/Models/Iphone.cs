using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projetos.Models
{
    public class Iphone : Smartphone // uma henranca da classe smartphone 
    {
        public Iphone(string numero, string imei, string modelo, int memoria) : base (numero, imei, modelo, memoria)
{
 // lembrar que depois do base, cololocar o body. 
}
        public override void InstalarApp(string nomeapp)
        {
            Console.WriteLine("Instalando app no Iphone...");
        }
    }
}