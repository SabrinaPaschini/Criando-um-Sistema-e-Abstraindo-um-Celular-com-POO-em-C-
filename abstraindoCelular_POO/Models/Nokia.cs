using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projetos.Models
{
    public class Nokia : Smartphone // herdou aqui, como que eu instancio essa classe, e o metodo abtrato precisa ser implementado aqui. 
    {

        public Nokia(string numero, string imei, string modelo, int memoria) : base (numero, imei, modelo, memoria) // chama o contructor da classe abstrata com a palavra reservada : base, o que faz iniciar os atributos  
        {
            
        }

        public override void InstalarApp(string nomeapp) // aqui é o método abstrato e precisa do overite para ser sobreescrito para essa classe 
        {
            Console.WriteLine("Instalando app do Nokia..."); 
        }

      
        
    }
}