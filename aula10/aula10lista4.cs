double largura, altura, área, perimetro;

Console.WriteLine("Digite a largura do retângulo: ");
largura = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a altura do retângulo: ");
altura = double.Parse(Console.ReadLine());

área = largura * altura;
perimetro = 2 * (largura + altura);

Console.WriteLine("Área do retângulo: " + área);
Console.WriteLine("Perímetro do retângulo: " + perimetro);