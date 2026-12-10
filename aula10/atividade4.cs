double largura, altura, área, perimetro;

console.WriteLine("Digite a largura do retângulo: ");
largura = double.Parse(console.ReadLine());

console.WriteLine("Digite a altura do retângulo: ");
altura = double.Parse(console.ReadLine());

área = largura * altura;
perimetro = 2 * (largura + altura);

console.WriteLine("Área do retângulo: " + área);
console.WriteLine("Perímetro do retângulo: " + perimetro);