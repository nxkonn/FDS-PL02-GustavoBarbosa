using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

string sair = "N";
int volta = 0;
int opcao;
int refeicao;
int numRefeicao = 0;
decimal preco = 0M;
decimal saldo = 0m;
decimal carregar;
decimal totalGasto = 0m;


Console.WriteLine("Iniciando Programa Cartão Cantina");
Console.WriteLine("--------------------------------");

do
{
   if (volta > 0)
   {
      Console.WriteLine("Pressione Enter para Continuar");
      Console.ReadLine();
   }
   Console.WriteLine("1 - Carregar");
   Console.WriteLine("2 - Comprar");
   Console.WriteLine("3 - Consultar");
   Console.WriteLine("0 - Sair");
   Console.WriteLine("Digite uma das Opções");
   if (!int.TryParse(Console.ReadLine(), out opcao) || opcao < 0 || opcao > 3)
   {
      Console.WriteLine("Opção Inválida");
      volta = 0;
      continue;
   }

   switch (opcao)
   {
      case 0:
         do
         {            
            Console.WriteLine("Tem Certeza que Deseja sair (S/N): ");
            sair = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
         } while (sair != "S" && sair != "N");
         continue;

      case 1:
         do
         {
            Console.WriteLine("Quanto deseja Carregar (1 - 50): ");
            if (!decimal.TryParse(Console.ReadLine(), out carregar) || carregar < 1 || carregar > 50)
            {
               Console.WriteLine("Valor Inválido, Digite um Numero (1 - 50).");
            }
         } while (carregar < 1 || carregar > 50);

         saldo += carregar;
         Console.WriteLine($"Saldo: {saldo:C2}");
         break;

      case 2:
         do
         {
            Console.WriteLine("1 - Prato do dia 3,20 EUR");
            Console.WriteLine("2 - Vegetariano 3,00 EUR");
            Console.WriteLine("3 - Sopa 0,80 EUR");
            Console.WriteLine("Digite o Numero da Refeição: ");
            if (!int.TryParse(Console.ReadLine(), out refeicao) || refeicao < 1 || refeicao > 3)
            {
               Console.WriteLine("Opção Inválida");
            }
         } while (refeicao < 1 || refeicao > 3);

         switch (refeicao)
         {
            case 1: preco = 3.20m; break;
            case 2: preco = 3.00m; break;
            case 3: preco = 0.80m; break;
         }

         if (saldo < preco)
         {
            Console.WriteLine("Saldo Insuficiente");
            volta = 1;
            continue;
         }

         saldo -= preco;
         totalGasto += preco;
         numRefeicao += 1;

         Console.WriteLine($"Saldo: {saldo:C2}");
         Console.WriteLine($"Total Gasto: {totalGasto:C2}");
         break;
      
      case 3:
         Console.WriteLine($"Saldo: {saldo:C2}");
         Console.WriteLine($"Total Gasto: {totalGasto:C2}");
         Console.WriteLine($"Número de Refeições: {numRefeicao}");
         break;
   }

   volta++;
} while (sair != "S");