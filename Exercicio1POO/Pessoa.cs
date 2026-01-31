using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio1POO
{
    internal class Pessoa
    {
        public string nome;
        public int idade; 

        public string maiorIdade(Pessoa p1, Pessoa p2)
        {
            string nome = p1.idade > p2.idade ? p1.nome : p2.nome;
            return nome; 
        }
    }
}
