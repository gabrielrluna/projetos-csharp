// See https://aka.ms/new-console-template for more information


//1. Média Aritmética: Crie uma função que receba três valores (double) e retorne a média aritmética.

/* static double MediaAritmetica(params double[] valores)
{
    if (valores.Length == 0)
        return 0;

    double soma = 0;

    for (int i = 0; i < valores.Length; i++)
    {
        soma += valores[i];
    }

    return soma / valores.Length;
}

Console.WriteLine(MediaAritmetica(10,20,30,40,50)); */

//2. Maior Valor: Crie uma função que receba dois números inteiros e retorne o maior valor (DICA: Existe uma função nativa para isso)
/* static string MaiorValor(double v1, double v2)
{
    return $"O maior valor digitado é {Math.Max(v1, v2)}";
}

Console.WriteLine("Digite dois valores:");
double valor1 = double.Parse(Console.ReadLine());
double valor2 = double.Parse(Console.ReadLine());

Console.WriteLine(MaiorValor(valor1, valor2)); */


//3.Área de um Retângulo: Crie uma função que receba a base e a altura de um retângulo e retorne a área.
/* static double AreaRetangulo(double baseRet, double altura)
{
    return baseRet * altura;
}

Console.WriteLine("Digite a base do Retângulo e, em seguida, a sua respectiva altura");
double baseRet = double.Parse(Console.ReadLine());
double altura = double.Parse(Console.ReadLine());
Console.WriteLine($"A área do retângulo é de {AreaRetangulo(baseRet,altura)}m²");*/


//4. Formato Americano: Usando funções nativas, transforme a data de hoje, que está no formato BR, no formato americano.
/* string dataAmericana = DateTime.Now.ToString("MM/dd/yyyy");
Console.WriteLine(dataAmericana); */

//5. Número Primo: Crie uma função que confira se um número é primo ou não.
/* static string NumeroPrimo(int numero)
{
   // Primeira verificação: Números menores que 2 não são primos
   if (numero < 2)
       return $"O número {numero} não é primo!";

   // Segunda verificação: verificar divisores até a raiz quadrada do número analisado
   for (int i = 2; i * i <= numero; i++)
   {
       if (numero % i == 0) // Terceira verificação: O resultado da divisão não pode ser "0"
           return $"O número {numero} não é primo!";
   }

   // Decisão final: É primo
   return $"O número {numero} é primo!";
}

Console.WriteLine("Digite um número: ");
int numero = int.Parse(Console.ReadLine());
Console.WriteLine(NumeroPrimo(numero)); */


//6. Troca de Caracteres: Crie uma função que substitua todos os espaços por hifens.

/* static string TrocaCaracteres(string texto)
{
    string textoAlt = texto.Replace(" ", "-");
    return texto;
}

Console.WriteLine("Digite uma frase a seguir: ");
string texto = Console.ReadLine();
Console.WriteLine($"O novo texto é '{TrocaCaracteres(texto)}'"); */


//DESAFIOS!!!!!!!!!!!!

//A. Palíndromo: Crie uma função que receba uma palavra e retorne true se for um palíndromo (ignorando maiúsculas e minúsculas).
//Console.WriteLine("Digite um texto: ");
/* static string Palindromo(string palavra)
{
    palavra = palavra.ToLower();
    char[] letras = palavra.ToCharArray();
    Array.Reverse(letras);

    string invertida = new string(letras);

    if(palavra == invertida)
    {
        return "A palavra "+ palavra +" é um palíndromo";
    } else
    {
        return "A palavra " + palavra +" não é um palíndromo";

    }
}

Console.WriteLine("Digite uma palavra: ");
string conferePalindromo = Console.ReadLine();
Console.WriteLine(Palindromo(conferePalindromo)); */

//B. Conta Palavras: Crie uma função que receba uma frase e retorne a quantidade de palavras contidas nela.

/* static int ContarPalavras(string frase)
{
    string[] palavras = frase.Split(' ');
    return palavras.Length;
}
Console.WriteLine("Insira uma frase: ");
string frase = Console.ReadLine();
Console.WriteLine($"A frase possui {ContarPalavras(frase)} palavras ");*/



//C. Idade Atual: Crie uma função que receba a data de nascimento de alguém e retorne a idade atual da pessoa.


//D. Validade: Crie uma função que receba uma data de vencimento e retorne se está "Vencido", se "Vence Hoje" ou se está "Dentro do Prazo".
static string VerificarVencimento(DateTime vencimento)
{
    DateTime hoje = DateTime.Today;

    if (vencimento < hoje)
        return "O produto está encido";
    else if (vencimento == hoje)
        return "O produto vence hoje";
    else
        return "O produto está dentro do prazo";
}
//Console.WriteLine()
DateTime dataVal = new DateTime(2000, 5, 10);
VerificarVencimento(dataVal);


//Console.WriteLine("Insira uma frase: ");
//string frase = Console.ReadLine();
//Console.WriteLine($"A frase possui {ContarPalavras(frase)} palavras "); */
