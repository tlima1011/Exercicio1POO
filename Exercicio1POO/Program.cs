using System;
namespace Exercicio1POO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pessoa p1 = new Pessoa();
            Pessoa p2 = new Pessoa();
            String nome = ""; 

            Console.WriteLine("Dados da primeira pessoa: ");
            Console.Write("Nome: ");
            string nome1 = Console.ReadLine();
            p1.nome = nome1;
            Console.Write("Idade: "); 
            int idade1 = int.Parse(Console.ReadLine());
            p1.idade = idade1; 
            
            Console.WriteLine("Dados da segunda pessoa: ");
            Console.Write("Nome: ");
            string nome2 = Console.ReadLine();
            p2.nome = nome2;
            Console.Write("Idade: ");
            int idade2 = int.Parse(Console.ReadLine());
            p2.idade = idade2; 
            
            Pessoa servico = new Pessoa();
            nome = servico.maiorIdade(p1, p2);
            
            Console.WriteLine($"Pessoa mais velha: {nome}");
        }
    }
}
