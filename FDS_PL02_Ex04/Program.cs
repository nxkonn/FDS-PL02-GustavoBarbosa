using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

int aluno = 0;
int aprovados = 0;
int reprovados = 0;
decimal maior = 0m;
decimal menor = 0m;
decimal nota = 0m;
decimal media = 0m;



Console.WriteLine("Deseja Adicionar as Notas Manualmente (S/N)?");
string auto = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

while (aluno < 1 || aluno > 30)
{
   Console.WriteLine("Digite a Quantidade de Alunos (1 - 30): ");
   if (!int.TryParse(Console.ReadLine(), out aluno) || aluno < 1 || aluno > 30)
   {
      Console.WriteLine("Valor Inválido, Digite un Inteiro (1 - 30): ");
   }
}

for (int i = 0; i < aluno; i++)
{
   if (auto == "N")
   {
      nota = Random.Shared.Next(1, 21);
      Console.WriteLine($"Nota do {i + 1}º Aluno: {nota}");
   }
   else
   {
      do
      {
         Console.WriteLine($"Digite a Nota do {i+1}º Aluno: ");
         if (!decimal.TryParse(Console.ReadLine(), out nota) || nota < 1 || nota > 20)
         {
            Console.WriteLine($"Valor Inválido");
         }
      } while (nota < 1 || nota > 20);
   }

   media += nota;

   if (i == 0)
   {
      maior = nota;
      menor = nota;
   }
   if (nota > maior) maior = nota;
   if (nota < menor) menor = nota;

   if (nota >= 9.5m) aprovados++;
   if (nota < 9.5m) reprovados++;
}

Console.WriteLine($"Média: {media / aluno:F2}");
Console.WriteLine($"Maior Nota: {maior}");
Console.WriteLine($"Menor Nota: {menor}");
Console.WriteLine($"Aprovados: {aprovados}");
Console.WriteLine($"Reprovados: {reprovados}");
