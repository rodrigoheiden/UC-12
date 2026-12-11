double peso, altura, imc;

Console.WriteLine("Digite seu peso (em kg): ");
peso = double.Parse(Console.ReadLine());

Console.WriteLine("Digite sua altura (em metros): ");
altura = double.Parse(Console.ReadLine());

imc = peso / (altura * altura);
Console.WriteLine("O IMC é: " + imc);

switch (imc)
{
    case double n when (n < 18.5):
        Console.WriteLine("você está abaixo do peso");
        break;

    case double n when (n >= 18.5 && n < 25):
        Console.WriteLine("você está com peso normal");
        break;

    case double n when (n >= 25 && n < 30):
        Console.WriteLine("você está com sobrepeso");
        break;

    case double n when (n >= 30):
        Console.WriteLine("você está com obesidade");
        break;
}