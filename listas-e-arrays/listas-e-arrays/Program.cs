//using System.Collections.Generic;

//ARRAYS E LISTS


//Array - Estrutura de tamanho fixo
// Tamanho definido de dados
// Não haverá aumento ou diminuição no tamanho
// Apenas um tipo de dado

//string[] diasSemana = new string[7]
    //{"Domingo","Segunda","Terça","Quarta","Quinta","Sexta","Sábado"};

//Console.WriteLine($"{diasSemana[5]},{diasSemana[3]}");


// Lists - Estrutura
// Pode variar o tamanho durante a sua execução

//Criando Lista
List<string> alunos = new List<string>();

//Adicionando itens à lista
alunos.Add("Jefferson");
alunos.Add("Alex");
alunos.Add("João I");
alunos.Add("Igor");
alunos.Add("Antônio");
alunos.Add("Rebeca");
alunos.Add("Rihanna");
alunos.Add("Ray");
alunos.Add("Giovanni");

//Listando itens da lista
//Console.WriteLine(alunos[5]);
//for (int i = 0; i < alunos.Count; i++)
//{
//    Console.WriteLine(alunos[i]);
//}

//foreach (string a in alunos)
//{
//    Console.WriteLine(a);
//}

//Removendo itens da lista
//alunos.Remove("Alex");
//alunos.RemoveAt(0);

//foreach (string a in alunos)
//{
//    Console.WriteLine(a);
//}

//Conferindo se existe item na lista
bool existeLayla = alunos.Contains("Layla");
bool existeRebeca = alunos.Contains("Rebeca");

//Console.WriteLine($"A Layla é {existeLayla}");
//Console.WriteLine($"A Rebeca é {existeRebeca}");

//Ordenando itens da lista

//alunos.Sort();
//alunos.Reverse();

//foreach (string a in alunos)
//{
//    Console.WriteLine(a);
//}

//alunos.Clear();
foreach (string a in alunos)
{
    Console.WriteLine(a);
}
