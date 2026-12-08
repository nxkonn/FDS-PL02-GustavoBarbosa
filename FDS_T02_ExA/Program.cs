// FDS - T02 - Exemplo A - Registro de Despesas

using System.Globalization;
CultureInfo.CurrentCulture = new CultureInfo("pt-PT");

decimal total = 0;
decimal despesa = 1;
int contador = 0;

Console.WriteLine("Iniciando Programa, Registro de Despesas.");
Console.WriteLine("Registo de despesas (0 para terminar):");
while (despesa != 0)
{
   Console.WriteLine($"Digite a {contador + 1}ª Despesa: ");
   if (!decimal.TryParse(Console.ReadLine(), out despesa))
   {
      Console.WriteLine("Valor Inváldo.");
      despesa = 1;
   } else if (despesa < 0)
   {
      Console.WriteLine("Valor Negativo Ignorado.");
      despesa = 1;
   } else if (despesa > 0)
   {
      contador++;
      total += despesa;
   }
}
Console.WriteLine($"Despesas registadas: {contador}");
Console.WriteLine($"Total: {total:F2} €");
if (contador < 1)
   Console.WriteLine("Sem Despesas, Não há média.");
else
   Console.WriteLine($"Média: {total / contador:F2}");
Console.WriteLine("Encerrando Programa...");