using System;

class Program
{
    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("1. Binarne na dziesiętne");
            Console.WriteLine("2. Dziesiętne na binarne");
            Console.WriteLine("3. Dziesiętne na szesnastkowe");
            Console.WriteLine("4. Szesnastkowe na dziesiętne");
            Console.WriteLine("5. Dziesiętne na ósemkowe");
            Console.WriteLine("6. Ósemkowe na dziesiętne");
            Console.WriteLine("7. Wyjście");
            Console.Write("Wybierz opcję: ");

            int.TryParse(Console.ReadLine(), out int x);
            Console.Clear();

            switch (x)
            {
                case 1:
                    Console.Write("Podaj liczbę binarną: ");
                    string bin = Console.ReadLine();
                    int decBin = BinToDec(bin);
                    if (decBin == -1)
                        Console.WriteLine("Podaj poprawny ciąg znaków");
                    else
                        Console.WriteLine("Wynik: " + decBin);
                    break;

                case 2:
                    Console.Write("Podaj liczbę dziesiętną: ");
                    if (int.TryParse(Console.ReadLine(), out int decVal2) && decVal2 >= 0)
                        Console.WriteLine("Wynik: " + DecToBin(decVal2));
                    else
                        Console.WriteLine("Błędna liczba dziesiętna!");
                    break;

                case 3:
                    Console.Write("Podaj liczbę dziesiętną: ");
                    if (int.TryParse(Console.ReadLine(), out int decVal3) && decVal3 >= 0)
                        Console.WriteLine("Wynik: " + DecToHex(decVal3));
                    else
                        Console.WriteLine("Błędna liczba dziesiętna!");
                    break;

                case 4:
                    Console.Write("Podaj liczbę szesnastkową: ");
                    string hex = Console.ReadLine();
                    int decHex = HexToDec(hex);
                    if (decHex == -1)
                        Console.WriteLine("Podaj poprawny ciąg znaków");
                    else
                        Console.WriteLine("Wynik: " + decHex);
                    break;

                case 5:
                    Console.Write("Podaj liczbę dziesiętną: ");
                    if (int.TryParse(Console.ReadLine(), out int decVal5) && decVal5 >= 0)
                        Console.WriteLine("Wynik: " + DecToOct(decVal5));
                    else
                        Console.WriteLine("Błędna liczba dziesiętna!");
                    break;

                case 6:
                    Console.Write("Podaj liczbę ósemkową: ");
                    string oct = Console.ReadLine();
                    int decOct = OctToDec(oct);
                    if (decOct == -1)
                        Console.WriteLine("Podaj poprawny ciąg znaków");
                    else
                        Console.WriteLine("Wynik: " + decOct);
                    break;

                case 7:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Niepoprawna opcja");
                    break;
            }

            if (running)
            {
                Console.WriteLine("\nENTER aby kontynuować...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }

    static int BinToDec(string bin_value)
    {
        int dec = 0;

        for (int i = 0; i < bin_value.Length; i++)
        {
            if (bin_value[i] == '0')
                dec += (int)Math.Pow(2, bin_value.Length - 1 - i) * 0;
            else if (bin_value[i] == '1')
                dec += (int)Math.Pow(2, bin_value.Length - 1 - i) * 1;
            else
                return -1;
        }

        return dec;
    }

    static string DecToBin(int dec)
    {
        if (dec < 0) return "Błąd: liczba ujemna";
        if (dec == 0) return "0";

        string bin = "";

        while (dec > 0)
        {
            bin = (dec % 2) + bin;
            dec /= 2;
        }

        return bin;
    }

    static string DecToHex(int dec)
    {
        if (dec < 0) return "Błąd: liczba ujemna";
        if (dec == 0) return "0";

        string digits = "0123456789ABCDEF";
        string hex = "";

        while (dec > 0)
        {
            int r = dec % 16;
            hex = digits[r] + hex;
            dec /= 16;
        }

        return hex;
    }

    static int HexToDec(string hex)
    {
        int dec = 0;
        string digits = "0123456789ABCDEF";
        hex = hex.ToUpper();

        for (int i = 0; i < hex.Length; i++)
        {
            int value = digits.IndexOf(hex[i]);
            if (value == -1)
                return -1;

            dec += value * (int)Math.Pow(16, hex.Length - 1 - i);
        }

        return dec;
    }

    static string DecToOct(int dec)
    {
        if (dec < 0) return "Błąd: liczba ujemna";
        if (dec == 0) return "0";

        string oct = "";

        while (dec > 0)
        {
            int r = dec % 8;
            oct = r + oct;
            dec /= 8;
        }

        return oct;
    }
    static int OctToDec(string oct)
    {
        int dec = 0;

        for (int i = 0; i < oct.Length; i++)
        {
            if (oct[i] < '0' || oct[i] > '7')
                return -1;

            int value = oct[i] - '0';
            dec += value * (int)Math.Pow(8, oct.Length - 1 - i);
        }

        return dec;
    }
}