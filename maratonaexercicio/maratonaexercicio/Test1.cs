


/*1. Saudação com Nome
Objetivo: Declarar variáveis, usar concatenação e interpolação.
Descrição: Crie um script que declare uma variável para o nome de 
uma pessoa e exiba uma saudação personalizada, por exemplo: "Olá, 
João! Bem - vindo ao nosso site!".
Dica: Utilize tanto a concatenação (.) quanto a interpolação dentro de 
uma string com aspas duplas. */




/*2. Conversão de Temperatura (Celsius para Fahrenheit)
Objetivo: Trabalhar com cálculos matemáticos e variáveis.
Descrição: Crie um script que converta uma temperatura em Celsius 
para Fahrenheit. A fórmula para conversão é: 
Dica: Declare uma constante para armazenar o valor 9/5 e faça o 
cálculo com a variável fornecida.*/




/*3. Impressão de Dados do Usuário
Objetivo: Concatenar e interpolar dados.
Descrição: Crie um script que solicite ao usuário seu nome, idade e 
cidade e depois mostre uma mensagem com essas informações. 
Exemplo: "Meu nome é João, tenho 25 anos e moro em São Paulo".
Dica: Use tanto concatenação quanto interpolação.*/




/*4. Empréstimo Bancário
Objetivo: Cálculos financeiros e declaração de variáveis.
Descrição: Crie um script que calcule o valor de uma parcela de um 
empréstimo, dado o valor total do empréstimo, a taxa de juros e o 
número de parcelas. Exemplo de fórmula: 
Dica: Utilize variáveis para o valor do empréstimo, a taxa de juros e o 
número de parcelas.*/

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





/*5. Conversor de Moeda
Objetivo: Trabalhar com variáveis, operadores e arredondamento.
Descrição: Crie um script que converta uma quantia em reais para 
dólares, com base em uma taxa de câmbio fornecida. Mostre o valor 
convertido com 2 casas decimais.
Dica: Use round() para arredondar o valor para 2 casas decimais.*/


{
    {
        // Declaração das variáveis
        double valorEmReais = 500.00;
        double taxaCambio = 5.25; // 1 dólar = 5.25 reais

        // Cálculo da conversão
        double valorEmDolares = valorEmReais / taxaCambio;

        // Arredondamento para 2 casas decimais
        valorEmDolares = Math.Round(valorEmDolares, 2);

        // Exibição dos resultados
        Console.WriteLine("===== Conversor de Moeda =====");
        Console.WriteLine($"Valor em reais: R$ {valorEmReais}");
        Console.WriteLine($"Taxa de câmbio: R$ {taxaCambio} por dólar");
        Console.WriteLine($"Valor em dólares: US$ {valorEmDolares}");
    }
}





/*6 . Calculadora de Desconto
Objetivo: Cálculos matemáticos e uso de variáveis.
Descrição: Crie um script que calcule o valor do desconto de um 
produto, dado o preço original e a porcentagem de desconto. Exemplo 
de fórmula: 
Dica: Use variáveis para armazenar o preço e a porcentagem do 
desconto e calcule o valor final*/

{
    {
        // Declaração das variáveis
        double precoOriginal = 250.00;
        double percentualDesconto = 15.0; // 15%

        // Cálculo do valor do desconto
        double valorDesconto = precoOriginal * (percentualDesconto / 100);

        // Cálculo do preço final
        double precoFinal = precoOriginal - valorDesconto;

        // Exibição dos resultados
        Console.WriteLine("===== Calculadora de Desconto =====");
        Console.WriteLine($"Preço original: R$ {precoOriginal}");
        Console.WriteLine($"Desconto: {percentualDesconto}%");
        Console.WriteLine($"Valor do desconto: R$ {valorDesconto:F2}");
        Console.WriteLine($"Preço final: R$ {precoFinal:F2}");
    }
}