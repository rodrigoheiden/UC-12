double K, F, C;
Console.Write("Digite a temperatura em fahrenheit: ");
F = double.Parse(Console.ReadLine());
C= (F - 32) * 5 / 9;
k = C + 273.15;

Console.WriteLine($"A temperatura em Celsius é {C} e em Kelvin é {K}");