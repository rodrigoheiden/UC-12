int númerodepessoas, valordaconta;
double total, porpessoa;

console.WriteLine("Digite o número de pessoas: ");
númerodepessoas = int.Parse(console.ReadLine());

console.WriteLine("Digite o valor da conta: ");
valordaconta = int.Parse(console.ReadLine());

total = valordaconta +  valordaconta * 10/100;
 porpessoa = total / númerodepessoas;

console.WriteLine("O valor total da conta com 10% de gorjeta é: " + total);
console.WriteLine("O valor por pessoa é: " + porpessoa);