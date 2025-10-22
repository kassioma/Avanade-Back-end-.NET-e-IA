using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avanade___Back_end_com_.NET_e_IA.Models
{
    public class Pessoa // Definição da classe Pessoa
    {
        public string? Nome { get; set; } // Propriedade para armazenar o nome da pessoa public int Idade { get; set; } // Propriedade para armazenar a idade da pessoa
        public int? Idade { get; set; }
        public void Apresentar()
        {
            Console.WriteLine($"Olá, meu nome é {Nome} e tenho {Idade} anos."); // Exemplo de método que apresenta a pessoa
        }

    }
}