double C, F, K;

int opcao;

do
{
Console.WriteLine("Escolha uma opção:");
Console.WriteLine("1 - Converter Celsius para Fahrenheit");
Console.WriteLine("2 - Tabuada");
Console.WriteLine("3 - Maior de dois números");
Console.WriteLine("0 - Sair");

opcao = int.Parse(Console.ReadLine());

switch (opcao)
{
    case 1:
        Console.WriteLine("Digite a temperatura em Celsius: ");
            C = double.Parse(Console.ReadLine());
      F = (C * 9 / 5) + 32;
      Console.WriteLine(" a temperatura em Fahrenheit é: " + F);
        break;

    case 2:
       int N, resultado;
       Console.WriteLine("Digite a tabuada de um número: ");
       N = int.Parse(Console.ReadLine());

for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{N} x {i} = {N * i}");
        }
        break;

    case 3:
        {
            double N1,N2;
            Console.WriteLine("Digite o primeiro número: ");
            N1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Digite o segundo número: ");
            N2 = double.Parse(Console.ReadLine());

            if (N1 > N2)
            {
                Console.WriteLine("O maior número é: " + N1);
            }
            else if (N2 > N1)
            {
                Console.WriteLine("O maior número é: " + N2);
            }
            else
            {
                Console.WriteLine("Os números são iguais.");
            }
        }
        break;
    default:
        Console.WriteLine("Opção inválida.");
        break;
}
} while (opcao != 0);

Console.WriteLine("Programa encerrado.");