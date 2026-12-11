//blibliotecas
using System.Numerics;
 //constantes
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
    return;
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