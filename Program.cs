using System;
using System.Text.RegularExpressions;

public class PasswordChecker
{
    public static (int passed, int total) EvaluatePassword(string password)
    {
        int total = 10;
        int passed = 0;

        if (!string.IsNullOrWhiteSpace(password) && password.Length >= 8)
            passed++;

        if (Regex.IsMatch(password, @"[A-Z]"))
            passed++;

        if (Regex.IsMatch(password, @"[a-z]"))
            passed++;

        if (Regex.IsMatch(password, @"[0-9]"))
            passed++;

        if (Regex.IsMatch(password, @"[\W_]"))
            passed++;

        if (!Regex.IsMatch(password, @"(.)\1{2,}"))
            passed++;

        if (!Regex.IsMatch(password, @"(?:012|123|234|345|456|567|678|789|987|876|765|654|543|432|321|210)"))
            passed++;

        if (!Regex.IsMatch(password, @"(?i)(admin|root|password|senha|qwerty|abc|login|user|guest|master|teste)"))
            passed++;
             
        if (!Regex.IsMatch(password, @"(?i)(abc|def|ghi|jkl|mno|pqr|stu|vwx|yz)"))
            passed++;

        if (!string.IsNullOrWhiteSpace(password))
            passed++;

        return (passed, total);
    }

    public static void Main()
   { Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("======= Validador De Senha =======");
Console.WriteLine("by NeonGhost");
Console.WriteLine("==================================");
Console.ResetColor();


        Console.Write("Digite a senha: ");
        string password = Console.ReadLine() ?? string.Empty;

        var (passed, total) = EvaluatePassword(password);

       if (passed == total){
          Console.WriteLine($"Forte");
       }
       else if (passed >= 6){
           Console.WriteLine($"Media");
        } else{
            Console.WriteLine($"Fraca");
        }
             
            
        Console.WriteLine($"Caracteres: {password.Length}");
        Console.WriteLine($"Testes: {total}");
        Console.WriteLine($"Aprovados: {passed}");
    }
}
