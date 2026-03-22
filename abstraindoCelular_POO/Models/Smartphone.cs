using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projetos.Models
{
    public abstract class Smartphone // abstract 
    {
       
        public string Numero { get; set;}
        private string Modelo { get; set; }
        private string IMEI { get; set;}
        private int Memoria{get; set;}
        public Smartphone(string numero, string imei, string modelo, int memoria)
        {
            Numero = numero; // constructor 
            Modelo = modelo;
            IMEI = imei; 
            Memoria = memoria; 
        }

        public void Ligar()
        {
            Console.WriteLine("Ligando do smartfone..."); 
        }

        public void ReceberLigacao()
        {
            Console.WriteLine("Recebendo ligacao do smarphone..."); 
        }

        public abstract void InstalarApp(string nomeapp); // tambem abstract, ele nao pode ter corpo, e quem herda, precisa obrigatoriamente implementar. 
       

    }
}