string pin = "2468";
int tentativa;

for (tentativa = 1; tentativa < 4; tentativa++)
{
   Console.WriteLine("Digite o seu PIN: ");
   string resposta = (Console.ReadLine() ?? "").Trim();

   if (resposta == pin) break;
   if (tentativa < 3) Console.WriteLine($"PIN Incorreto, Restam {3 - tentativa} tentativas.");
}

if (tentativa > 3) Console.WriteLine("Cartão bloqueado.");
else Console.WriteLine("Acesso Permitido.");
