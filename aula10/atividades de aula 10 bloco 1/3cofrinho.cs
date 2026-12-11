double meta, valordeposito, mes = 0;

Console.WriteLine("Digite o valor da meta: ");
meta = double.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor do depósito: ");
valordeposito = double.Parse(Console.ReadLine());


while (meta > 0)
{
    meta -= valordeposito;
    mes++;
    Console.WriteLine($"Mês {mes}: {valordeposito*mes}");
}

Console.WriteLine($"serão necessários {mes} meses para atingir a meta de {meta + valordeposito*mes}");