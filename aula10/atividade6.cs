int numerodomes;

console.WriteLine("Digite o número do mês: ");
numerodomes = int.Parse(console.ReadLine());

switch (numerodomes)
{
    case 1:
        console.WriteLine("Janeiro");
        break;
    case 2:
        console.WriteLine("Fevereiro");
        break;
    case 3:
        console.WriteLine("Março");
        break;
    case 4:
        console.WriteLine("Abril");
        break;
    case 5:
        console.WriteLine("Maio");
        break;
    case 6:
        console.WriteLine("Junho");
        break;
    case 7:
        console.WriteLine("Julho");
        break;
    case 8:
        console.WriteLine("Agosto");
        break;
    case 9:
        console.WriteLine("Setembro");
        break;
    case 10:
        console.WriteLine("Outubro");
        break;
    case 11:
        console.WriteLine("Novembro");
        break;
    case 12:
        console.WriteLine("Dezembro");
        break;
    default:
        console.WriteLine("Mês inválido.");
        break;
}