int a, b, c;
double delta, x1, x2;

console.WriteLine("Digite as constantes a, b e c, " +
    "separadas pela tecla ENTER: ");
    a = int.Parse(Console.ReadLine());
    b = int.Parse(Console.ReadLine());
    c = int.Parse(Console.ReadLine());

    delta = b * b - 4 * a * c;

if (delta >= 0);
{
    x1 = (-b + Math.Sqrt(delta)) / (2 * a);
    x2 = (-b - Math.Sqrt(delta)) / (2 * a);

    Console.WriteLine($"As raizes para são {x1} e {x2}");
}
else
{
    Console.WriteLine("Você tem duas raízes complexas");
}