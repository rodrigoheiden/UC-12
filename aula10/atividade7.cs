int N, soma = 0;

console.WriteLine("Digite um número inteiro positivo: ");
N = int.Parse(console.ReadLine());

for (int i = 1; i <= N; i++)
{
    soma += i;
}

console.WriteLine("A soma dos números de 1 até " + N + " é: " + soma);