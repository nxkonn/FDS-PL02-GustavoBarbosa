bool valido = false;
int altura = 0;

do
{
   Console.WriteLine("Excolha a Altura, Digite um Inteiro (1- 15): ");
   valido = int.TryParse(Console.ReadLine(), out altura) && (altura >= 1 && altura <= 15);

   if (!valido)
   {
   Console.WriteLine("Valor Inválido, Digite um Inteiro (1- 15).");
   return;
   }

} while (!valido);

for (int i = 0; i < altura; i++)
{
   for (int k = 0; k < i+1; k++)
   {
      Console.Write("* ");
   }
   Console.WriteLine();
}

for (int i = 0; i < altura; i++)
{
   for (int k = 0; k < altura; k++)
   {
      int num = (k + 1) * (i + 1); 
      if ((num / 10) < 1)
      {
         Console.Write($"00{num} ");
      } else if ((num / 100) < 1)
      {
         Console.Write($"0{num} ");
      }
      else
      {
         Console.Write($"{num} ");
      }
   }
   Console.WriteLine();
}