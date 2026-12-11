int númerodepessoas, valordaconta;
double total, porpessoa;

Console.WriteLine("Digite o número de pessoas: ");
númerodepessoas = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor da conta: ");
valordaconta = int.Parse(Console.ReadLine());

total = valordaconta +  valordaconta * 10/100;
 porpessoa = total / númerodepessoas;

Console.WriteLine("O valor total da conta com 10% de gorjeta é: " + total);
Console.WriteLine("O valor por pessoa é: " + porpessoa);