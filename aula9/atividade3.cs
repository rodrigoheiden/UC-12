string nome;
int ano, idade;


Console.Write("Digite seu nome: ");
nome = Console.ReadLine();

Console.Write("digite seu ano de nascimento: ");
ano = int.Parse(Console.ReadLine());
idade = 2026 - ano;

Console.WriteLine($"Olá {nome}, você tem {idade} anos.");