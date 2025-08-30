using System;

class Program
{
    static int CalcularDigitosVerificadores(string cpfBase)
    {
        int CalcularDigito(string cpf, int multiplicadorInicial)
        {
            int soma = 0;
            int peso = multiplicadorInicial;

            for (int i = cpf.Length - 1; i >= 0; i--)
            {
                int numero = int.Parse(cpf[i].ToString());
                soma += numero * peso++;
            }

            int resto = soma % 11;

            if (resto >= 2)
            {
                return 11 - resto;
            }
            else
            {
                return 0;
            }
        }

        int primeiroDigito = CalcularDigito(cpfBase, 2);
        int segundoDigito = CalcularDigito(cpfBase + primeiroDigito, 2);

        return int.Parse($"{primeiroDigito}{segundoDigito}");
    }

    static bool TodosNumeros(string cpf)
    {
        for (int i = 0; i < cpf.Length; i++)
        {
            if (!char.IsDigit(cpf[i]))
            {
                return false;
            }
        }
        return true;
    }

    static bool TodosDigitosIguais(string cpf)
    {
        char primeiro = cpf[0];
        for (int i = 1; i < cpf.Length; i++)
        {
            if (cpf[i] != primeiro)
            {
                return false;
            }
        }
        return true;
    }

    static void Main(string[] args)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Bem-vindo ao programa de validação de CPF.\n");

        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine("ATENÇÃO!");
        Console.WriteLine("Digite o CPF no formato '111.444.777-35' ou '11144477735'.\n");

        char repetir;
        do
        {
            string cpfInput;

            do
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Digite o seu CPF: ");
                cpfInput = Console.ReadLine().Replace(".", "").Replace("-", "");

                if (cpfInput.Length != 11 || !TodosNumeros(cpfInput) || TodosDigitosIguais(cpfInput))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("CPF inválido! Digite um CPF válido.\n");
                    Console.ForegroundColor = ConsoleColor.White;
                }

            } while (cpfInput.Length != 11 || !TodosNumeros(cpfInput) || TodosDigitosIguais(cpfInput));

            int digitosInformados = int.Parse(cpfInput.Substring(9, 2));
            string cpfBase = cpfInput.Substring(0, 9);
            int digitosGerados = CalcularDigitosVerificadores(cpfBase);

            if (digitosInformados == digitosGerados)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("CPF VÁLIDO!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("CPF INVÁLIDO!");
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\nDeseja validar outro CPF? (S para sim): ");
            repetir = Console.ReadKey().KeyChar;
            Console.Clear();

        } while (char.ToUpperInvariant(repetir) == 'S');
    }
}
