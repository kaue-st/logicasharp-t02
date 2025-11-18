
{
    {
        // Declaração das variáveis
        double valorEmprestimo = 10000; // valor total do empréstimo
        double taxaJuros = 0.02;        // taxa de juros (2% = 0.02)
        int numeroParcelas = 12;        // número de parcelas

        // Cálculo do valor total com juros compostos
        double valorFinal = valorEmprestimo * Math.Pow((1 + taxaJuros), numeroParcelas);

        // Cálculo do valor de cada parcela
        double valorParcela = valorFinal / numeroParcelas;

        Console.WriteLine("=== Cálculo de Empréstimo Bancário ===");
        Console.WriteLine($"Valor do Empréstimo: R$ {valorEmprestimo}");
        Console.WriteLine($"Taxa de Juros: {taxaJuros * 100}% ao mês");
        Console.WriteLine($"Número de Parcelas: {numeroParcelas}");
        Console.WriteLine($"Valor Final com Juros: R$ {valorFinal:F2}");
        Console.WriteLine($"Valor de Cada Parcela: R$ {valorParcela:F2}");
    }
}