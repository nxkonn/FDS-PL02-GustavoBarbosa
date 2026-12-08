int soma = 0;
int multiplo = 0;
int num = 0;
bool resposta;

Console.WriteLine("Digite um Numero Inteiro (1 - 50):");
do
{
   resposta = int.TryParse(Console.ReadLine(), out num)
   && num >= 1 && num <= 50;
   if (!resposta)
   {
   Console.WriteLine("Valor Inválido, Digite um inteiro de (1 - 50):");
   }
} while (!resposta);

for (int i = 0; i < num; i++)
{
   Console.Write($"{i + 1} ");
   soma += i + 1;
   if ((i + 1) % 3 == 0)
      multiplo++;
}

Console.WriteLine($"\nSoma: {soma}");
Console.WriteLine($"Multiplos de 3: {multiplo}");