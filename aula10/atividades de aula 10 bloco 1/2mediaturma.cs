double nota1, nota2, nota3, media;

Console.WriteLine("Digite a primeira nota: ");
nota1 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a segunda nota: ");
nota2 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a terceira nota: ");
nota3 = double.Parse(Console.ReadLine());

media = (nota1 + nota2 + nota3) / 3;
Console.WriteLine("A média da turma é: " + media);

switch (media)
{
    case >= 7:
    Console.WriteLine("A turma está aprovada.");
    break;
    case <=6:
    Console.WriteLine("A turma está reprovada.");
}