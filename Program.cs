using System;
using System.Collections.Generic; // Necessário para usar List (Atividade 7)
using System.Globalization;     // Necessário para formatação de moeda/cultura (Guia)

class Program
{
    static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");

        while (true)
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("            MENU DE ATIVIDADES - LISTA 2          ");
            Console.WriteLine("==================================================");
            Console.WriteLine("1 - Contagem de Pares e Ímpares (While)");
            Console.WriteLine("2 - Jogo de Adivinhação (Do While)");
            Console.WriteLine("3 - Soma de Números Positivos (Acumuladora)");
            Console.WriteLine("4 - Verificar Números Primos");
            Console.WriteLine("5 - Série de Fibonacci");
            Console.WriteLine("6 - Média de Temperaturas (Array)");
            Console.WriteLine("7 - Lista de Compras Inteligente (List)");
            Console.WriteLine("0 - Sair do Programa");
            Console.WriteLine("==================================================");
            Console.Write("Escolha qual atividade deseja executar: ");
            
            string opcao = Console.ReadLine();
            Console.Clear();

            switch (opcao)
            {
                case "1":
                    ExecutarAtividade1();
                    break;
                case "2":
                    ExecutarAtividade2();
                    break;
                case "3":
                    ExecutarAtividade3();
                    break;
                case "4":
                    ExecutarAtividade4();
                    break;
                case "5":
                    ExecutarAtividade5();
                    break;
                case "6":
                    ExecutarAtividade6();
                    break;
                case "7":
                    ExecutarAtividade7();
                    break;
                case "0":
                    Console.WriteLine("Saindo do programa... Até logo!");
                    return;
                default:
                    Console.WriteLine("Opção inválida! Pressione qualquer tecla para tentar novamente.");
                    break;
            }

            Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
            Console.ReadKey();
        }
    }

    static void ExecutarAtividade1()
    {
        Console.WriteLine("=== ATIVIDADE 1: PARES E ÍMPARES ===");
        int pares = 0;
        int impares = 0;
        
        Console.WriteLine("Digite os números (Digite 0 para parar):");
        
        // Loop continua até o usuário digitar exatamente 0
        while (true)
        {
            Console.Write("Número: ");
            int numero = int.Parse(Console.ReadLine());

            if (numero == 0)
            {
                break; // Critério de parada requisitado
            }

            if (numero % 2 == 0)
            {
                pares++;
            }
            else
            {
                impares++;
            }
        }

        Console.WriteLine("\n--- RESULTADO FINAL ---");
        Console.WriteLine($"Quantidade de números pares: {pares}");
        Console.WriteLine($"Quantidade de números ímpares: {impares}");
    }

    static void ExecutarAtividade2()
    {
        Console.WriteLine("=== ATIVIDADE 2: JOGO DE ADIVINHAÇÃO ===");
        
        Random gerador = new Random();
        int numeroSecreto = gerador.Next(1, 101); // Gera de 1 a 100
        int palpite;

        Console.WriteLine("Tente adivinhar o número secreto entre 1 e 100!");

        // Requisito obrigatório: uso do Do While
        do
        {
            Console.Write("Digite o seu palpite: ");
            palpite = int.Parse(Console.ReadLine());

            if (palpite < numeroSecreto)
            {
                Console.WriteLine("O número secreto é MAIOR do que o seu palpite.\n");
            }
            else if (palpite > numeroSecreto)
            {
                Console.WriteLine("O número secreto é MENOR do que o seu palpite.\n");
            }

        } while (palpite != numeroSecreto);

        Console.WriteLine($"\n🎉 Parabéns! Você acertou. O número era {numeroSecreto}.");
    }

    static void ExecutarAtividade3()
    {
        Console.WriteLine("=== ATIVIDADE 3: SOMA DE POSITIVOS ===");
        double acumuladora = 0; // Variável acumuladora solicitada

        Console.WriteLine("Digite números positivos para somar (Digite um NEGATIVO para encerrar):");

        while (true)
        {
            Console.Write("Digite um número: ");
            double numero = double.Parse(Console.ReadLine());

            // Se for negativo, encerra o laço imediatamente sem acumular
            if (numero < 0)
            {
                break;
            }

            acumuladora += numero;
        }

        Console.WriteLine($"\nA soma total dos números positivos digitados é: {acumuladora}");
    }

    static void ExecutarAtividade4()
    {
        Console.WriteLine("=== ATIVIDADE 4: VERIFICAR NÚMERO PRIMO ===");
        Console.Write("Digite um número inteiro: ");
        int numero = int.Parse(Console.ReadLine());

        int divisores = 0;

        // For para contar quantos divisores o número possui
        for (int i = 1; i <= numero; i++)
        {
            if (numero % i == 0)
            {
                divisores++;
            }
        }

        // Validação com base na quantidade de divisores encontrados
        if (divisores == 2)
        {
            Console.WriteLine($"O número {numero} é PRIMO (possui apenas 2 divisores: 1 e ele mesmo).");
        }
        else
        {
            Console.WriteLine($"O número {numero} NÃO é primo (possui {divisores} divisores).");
        }
    }

    static void ExecutarAtividade5()
    {
        Console.WriteLine("=== ATIVIDADE 5: SÉRIE DE FIBONACCI ===");
        Console.Write("Quantos termos da sequência de Fibonacci você deseja visualizar? ");
        int termos = int.Parse(Console.ReadLine());

        if (termos <= 0)
        {
            Console.WriteLine("Por favor, insira um número maior que zero.");
            return;
        }

        int a = 0;
        int b = 1;

        Console.Write("Sequência gerada: ");

        for (int i = 1; i <= termos; i++)
        {
            Console.Write(a + (i == termos ? "" : ", "));

            // Lógica para avançar na sequência de Fibonacci
            int proximo = a + b;
            a = b;
            b = proximo;
        }
        Console.WriteLine();
    }

    static void ExecutarAtividade6()
    {
        Console.WriteLine("=== ATIVIDADE 6: MÉDIA DE TEMPERATURAS ===");
        
        // Requisito 1: Array de double fixo com 7 posições
        double[] temperaturas = new double[7];
        double soma = 0;

        // Requisito 2: Laço for para leitura
        for (int i = 0; i < temperaturas.Length; i++)
        {
            Console.Write($"Digite a temperatura do dia {i + 1}: ");
            temperaturas[i] = double.Parse(Console.ReadLine());
        }

        // Requisito 3: Laço foreach para somar e calcular a média
        foreach (double temp in temperaturas)
        {
            soma += temp;
        }
        double media = soma / temperaturas.Length;

        // Exibe a média formatada de acordo com o Guia fornecido (:F2 ou :G)
        Console.WriteLine($"\nMédia das temperaturas da semana: {media:F2}°C");
        Console.WriteLine("Dias que ficaram ACIMA da média:");

        // Requisito 4: Segundo foreach para filtrar os valores maiores que a média
        for (int i = 0; i < temperaturas.Length; i++)
        {
            if (temperaturas[i] > media)
            {
                Console.WriteLine($"-> Dia {i + 1}: {temperaturas[i]}°C");
            }
        }
    }

    static void ExecutarAtividade7()
    {
        Console.WriteLine("=== ATIVIDADE 7: LISTA DE COMPRAS INTELIGENTE ===");
        
        // Requisito 1: Utilizar List<string>
        List<string> listaCompras = new List<string>();

        // Requisito 2: Laço while adicionando com .Add() até digitar "fim"
        while (true)
        {
            Console.Write("Cadastre um produto (ou digite 'fim' para encerrar): ");
            string produto = Console.ReadLine();

            // Ignora maiúsculas ou minúsculas para fechar o programa com segurança
            if (produto.ToLower() == "fim")
            {
                break;
            }

            listaCompras.Add(produto);
        }

        // Requisito 3: Utilizar .Sort() para ordenar em ordem alfabética
        listaCompras.Sort();

        Console.WriteLine("\n--- PRODUTOS EM ORDEM ALFABÉTICA QUE COMEÇAM COM 'A' ---");
        
        // Requisito 4: foreach + if com o método .StartsWith("A")
        int contadorFiltro = 0;
        foreach (string item in listaCompras)
        {
            // Usamos StringComparison para aceitar tanto "A" quanto "a"
            if (item.StartsWith("A", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"- {item}");
                contadorFiltro++;
            }
        }

        if (contadorFiltro == 0)
        {
            Console.WriteLine("Nenhum item cadastrado começa com a letra 'A'.");
        }
    }
}