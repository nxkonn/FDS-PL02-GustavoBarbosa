const int maxTentativas = 7;
int tentativa = 0;
bool resposta = false;
int secreto = Random.Shared.Next(1, 101);
//secreto = 42;

Console.WriteLine("Adivinhe um Número de 1 a 100.");


while (tentativa < maxTentativas && !resposta)
{
   Console.WriteLine($"Você ainda tem {maxTentativas - (tentativa)} tentativas.");
   Console.WriteLine($"Digite um Número (1 - 100): ");
   if (!int.TryParse(Console.ReadLine(), out int num) || num < 1 || num > 100)
   {
      Console.WriteLine("Valor inválido.");
      continue;
   }

   if (num == secreto) resposta = true;
   else
   {
      if (num > secreto) Console.WriteLine("O número é menor.");
      else Console.WriteLine("O número é maior.");
   }

   tentativa++;
}

if (resposta) Console.WriteLine($"Parabéns! Você acertou o número secreto {secreto} na {tentativa}ª tentativa.");
else Console.WriteLine($"Suas tentativas acabaram. O número secreto era {secreto}.");