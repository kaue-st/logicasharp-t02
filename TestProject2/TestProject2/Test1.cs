namespace CalculadoraDesconto
{
    class Program
    {
        static void Main(string[] args)
        {
            double precoOriginal, porcentagemDesconto, valorDesconto, precoFinal;

            Console.Write("Digite o preço original do produto: R$ ");
            precoOriginal = double.Parse(Console.ReadLine());

            Console.Write("Digite a porcentagem de desconto: ");
            porcentagemDesconto = double.Parse(Console.ReadLine());

            valorDesconto = precoOriginal * (porcentagemDesconto / 100);
            precoFinal = precoOriginal - valorDesconto;

            Console.WriteLine($"\nValor do desconto: R$ {valorDesconto:F2}");
            Console.WriteLine($"Preço final com desconto: R$ {precoFinal:F2}");
        }
    }
}