// See https://aka.ms/new-console-template for more information
while (true)
{
    Console.WriteLine("=== Exercícios ===");
    Console.WriteLine("1) Média Aritmética (3 valores double)");
    Console.WriteLine("2) Maior Valor (3 valores double)");
    Console.WriteLine("3) Área de um Retângulo (base e altura - double)");
    Console.WriteLine("4) Formato Americano (data de hoje)");
    Console.WriteLine("5) Número Primo (checar se é primo)");
    Console.WriteLine("6) Troca de caracteres (espaço por hifen)");
    Console.WriteLine("7) Palindro? ");
    Console.WriteLine("8) Contar palavras da frase ");
    Console.WriteLine("9) Contar idade ");
    Console.WriteLine("10) Contar vencimento ");
    Console.WriteLine("0) Sair");
    Console.Write("Escolha uma opção: ");

    string opcao = Console.ReadLine();
    Console.WriteLine();

    switch (opcao)
    {
        case "1":
            // Média Aritmética
            double n1, n2, n3;
            Console.Write("Digite o valor de n1: ");
            n1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite o valor de n2: ");
            n2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite o valor de n3: ");
            n3 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine($"Media: {media(n1, n2, n3)}");
            Pausar();
            break;

        case "2":
            // Maior Valor (mantido como 3 doubles, conforme seu código)
            double m1, m2, m3;
            Console.Write("Digite o valor de m1: ");
            m1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite o valor de m2: ");
            m2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite o valor de m3: ");
            m3 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine($"Maximo: {maximo(m1, m2, m3)}");
            Pausar();
            break;

        case "3":
            // Área de um Retângulo
            double b, h;
            Console.Write("Digite a base: ");
            b = Convert.ToDouble(Console.ReadLine());
            Console.Write("Digite a altura: ");
            h = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine($"Area retangulo: {areaRetangulo(b, h)}");
            Pausar();
            break;

        case "4":
            // Formato Americano
            DateTime hoje = DateTime.Today;
            Console.WriteLine($"Data BR: {hoje}");
            string us = hoje.ToString("MM/dd/yyyy");
            Console.WriteLine($"Data US: {us}");
            Pausar();
            break;

        case "5":
            // Número Primo
            Console.Write("Digite um número: ");
            float n = float.Parse(Console.ReadLine());
            numeroPrimo(n);
            Pausar();
            break;

        case "6":
            //Troca caractere
            Console.Write("Digite uma frase: ");
            string fr = Console.ReadLine();
            trocaCaract(fr);
            Pausar();
            break;

        case "7":
            //Palindro
            Console.WriteLine("Digite uma palavra: ");
            string pal = Console.ReadLine();
            EhPalindromo(pal);
            Pausar();
            break;

        case "8":
            //Contar palavras
            Console.Write("Digite uma frase: ");
            string fra = Console.ReadLine();
            contarPal(fra);
            Pausar();
            break;

        case "9":
            // Contar idade
            Console.Write("Digite sua data de nascimento (dd/MM/yyyy): ");

            DateTime data = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            contarId(data);
            Pausar();
            break;

        case "10":
            // Contar idade
            Console.Write("Digite a data de vencimento (dd/MM/yyyy): ");

            DateTime dat = DateTime.ParseExact(Console.ReadLine(),
                                                       "dd/MM/yyyy",
                                                       System.Globalization.CultureInfo.InvariantCulture);
            contVenc(dat);
            Pausar();
            break;
        case "0":
            Console.WriteLine("Saindo... Até mais!");
            return;

        default:
            Console.WriteLine("Opção inválida. Tente novamente.");
            break;
    }

    Console.Clear(); // limpa a tela a cada ciclo (opcional)
}
    
 
 
    // 1) Média Aritmética
    static double media(double a, double b, double c)
{
    double[] media = { a, b, c };
    double avarage = media.Average();

    return avarage;
}

// 2) Maior Valor (mantido com 3 doubles e usando Max())
static double maximo(double a, double b, double c)
{
    double[] maximo = { a, b, c };
    double mathMax = maximo.Max();

    return mathMax;
}

// 3) Área de um Retângulo
static double areaRetangulo(double a, double b)
{
    double[] areaRetangulo = { a, b }; // mantido, mesmo não sendo usado
    double areaRet = a * b;

    return areaRet;
}

// 5) Número Primo (mantido como void e imprimindo)
static void numeroPrimo(float a)
{
    if (a < 2)
    {
        Console.WriteLine("Não é primo");
        return;
    }

    for (int i = 2; i*i < a; i++)
    {
        if (a % i == 0)
        {
            Console.WriteLine("Não é primo");
            return;
        }
    }

    Console.WriteLine("É primo");
}

// 6) Troca de caracteres (espaço por hifen)
static void trocaCaract(string frase)
{
    frase = frase.Replace(" ","-");
    Console.WriteLine(frase);
    return;
}
// 7) Palindromo

static void EhPalindromo(string palavra)
{
    string invertida = new string(palavra.Reverse().ToArray());
    if (palavra == invertida)
    {
        Console.WriteLine("É um palindromo");
        return;
    }
    else
    {
        Console.WriteLine("Não é um palindromo!");
        return;
    }
}

//8 Contar palavras

static void contarPal(string frase)
{
    Console.WriteLine($"São {frase.Split(" ").Length} palavras");
}


// 9 Contar idade
static void contarId(DateTime dt)
{
    DateTime hoje = DateTime.Today;

    if (dt > hoje)
    {
        Console.WriteLine("Data no futuro, digite uma válida!");
        return;
    }

    int idade = hoje.Year - dt.Year;

    // Se ainda não fez aniversário neste ano, diminui 1
    if (hoje.Month < dt.Month || (hoje.Month == dt.Month && hoje.Day < dt.Day))
    {
        idade--;
    }

    Console.WriteLine($"Idade: {idade} anos");
}

//10 Data de vencimento
static void contVenc(DateTime dataVal)
{
    DateTime hoje = DateTime.Today;
    if (dataVal > hoje)
    {
        Console.WriteLine($"Produto ainda valido até {dataVal}");
        return;
    }
    else if (dataVal == hoje)
    {
        Console.WriteLine("Produto vencendo hoje!");
        return;
    }
    else
    {
        Console.WriteLine("Produto vencido!");
        return;
    }
}
// Utilitário opcional para pausar
static void Pausar()
{
    Console.WriteLine();
    Console.Write("Pressione qualquer tecla para continuar...");
    Console.ReadKey(true);
    Console.WriteLine();
}