namespace Teste_Tecnico___Codebase;

public class Palindromo
{
    static void Main(string[] args)
    {
        string texto = Console.ReadLine();

        int esquerda = 0;
        int direita = texto.Length - 1; 

        while (esquerda < direita)
        {
            if (texto[esquerda] != texto[direita])
            {
                Console.WriteLine("Não é Palindromo");
                return;
            }
            esquerda++;
            direita--;

        }
        Console.WriteLine("É Palindromo");
    }
}