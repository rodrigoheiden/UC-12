using System.Numerics;
double C, F, K;
int opcao;

do
{
Console.WriteLine("Escolha uma opção:");
Console.WriteLine("1 - Converter Celsius para Fahrenheit");
Console.WriteLine("2 - Tabuada");
Console.WriteLine("3 - Maior de dois números");
Console.WriteLine("4 - Bhaskara");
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
            Console.WriteLine("Digite o primeiro número: ");4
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

    case 4:
            {

double a, b, c, delta;
Complex raizDelta, x1, x2;
 
Console.WriteLine("Digite as constantes a, b e c, " +
    "separadas pela tecla ENTER: ");
    //transformando o texto do 'a' em número e guardando essa informação
a = double.Parse(Console.ReadLine());
 //se 'a' é igual a 0, para o programa
if (a == 0)
{
    Console.WriteLine("Uma equacao quadratica " +
        "necessita que o valor de a " +
        "seja diferente de 0");
    break;
}
 //tranformando o texto do 'b' e 'c' em número e guardando essas informações
b = double.Parse(Console.ReadLine());
c = double.Parse(Console.ReadLine());
 //fórmula de delta
delta = (b * b) - 4 * a * c;
 
// Uma conta so, para qualquer delta
raizDelta = Complex.Sqrt(delta);
x1 = (-b + raizDelta) / (2 * a);
x2 = (-b - raizDelta) / (2 * a);
 //se delta for maior ou igual a 0, ele mostra as raízes reais
if (delta >= 0)
{
    Console.WriteLine($"As raizes para {a}, {b} e {c} " +
        $"sao {x1.Real} e {x2.Real}.");
}
//senão, mostra as raízes complexas 
else
{
    Console.WriteLine("Voce tem duas raizes complexas");
 
    Console.WriteLine($"As raizes para {a}, {b} e {c} sao:");
    Console.WriteLine($"x1 = {x1.Real} + {x1.Imaginary}i");
    Console.WriteLine($"x2 = {x2.Real} - {-x2.Imaginary}i");
}
break;
            }
    default:
        Console.WriteLine("Opção inválida.");
        break;
}
} while (opcao != 0);

Console.WriteLine("Programa encerrado.");