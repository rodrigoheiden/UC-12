int N, soma = 0;

Console.WriteLine("Digite um número inteiro positivo: ");
N = int.Parse(Console.ReadLine());

for (int i = 1; i <= N; i++)
{
    soma += i;
}

Console.WriteLine("A soma dos números de 1 até " + N + " é: " + soma);