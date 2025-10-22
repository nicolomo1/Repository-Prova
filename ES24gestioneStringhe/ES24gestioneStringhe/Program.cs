using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ES24gestioneStringhe
{
    internal class Program
    {
        static void Main(string[] args)
        {//aggiungere un punto: alfabeto farfallino (ad ogni vocale aggiungo la f con la vocale) (es: ciao-----> cifiafao
            int scelta, contV=0, contC=0, contS=0;
            string frase, f;
            frase = inputFrase();
            do
            {
                Console.WriteLine("\n1. Al contrario\n2. Conta vocali, consonanti e spazi\n3. Palindroma\n4. Fine");
                do
                {
                    Console.Write("\nFai la tua scelta: ");
                } while (!int.TryParse(Console.ReadLine(), out scelta));
                switch (scelta)
                {
                    case 1:
                        f = contrario(frase);
                        Console.WriteLine(f);
                        break;
                    case 2:
                        contaCaratteri(frase, ref contC, ref contV, ref contS);
                        Console.WriteLine($"Vocali: {contV.ToString()}\nConsonanti: {contC.ToString()}\nSpazi: {contS.ToString()}");
                        break;
                    case 3:
                        if (palindroma(frase))
                        {
                            Console.WriteLine($"{frase} e' palindroma");
                        }
                        else
                        {
                            Console.WriteLine($"{frase} non e' palindroma");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Fine del programma.");
                        break;
                    default:
                        Console.WriteLine("Input non valido. Riprovare.");
                        break;
                }
                Console.ReadKey();
            } while (scelta != 4);
        }

        private static string inputFrase()
        {
            string frase = "";
            bool a = false;
            do
            {
                Console.Write("Inserisci una parola/frase: ");
                frase = Console.ReadLine().Trim().ToUpper();
                a = false;
                for (int i = 0; i < frase.Length; i++)
                {
                    if ((!char.IsLetter(frase[i]) && !char.IsWhiteSpace(frase[i])) || frase.Length < 2)
                    {
                        a = true;
                    }
                }
            } while (a);
            return frase;
        }

        private static bool palindroma(string frase)
        {
            bool pal = true;
            int cont = - 1;
            int cont2 = frase.Length;
            //METODO 1:
            //if (frase != contrario(frase))
            //    pal=false;
            //METODO 2:
            while (pal && cont<= cont2)
            {
                cont++;
                cont2--;
                if (frase[cont] != frase[cont2])
                {
                    pal = false;
                }
            }
            return pal;
        }

        private static void contaCaratteri(string frase, ref int contC, ref int contV, ref int contS)
        {
            char c;
            for(int i=0; i< frase.Length; i++)
            {
                c=frase[i]; //esamino ogni singolo carattere
                switch (c)
                {
                    case 'A':
                    case 'E':
                    case 'I':
                    case 'O':
                    case 'U':
                        contV++;
                        break;
                    case ' ':
                        contS++;
                        break;
                    default:
                        contC++;
                        break;
                }
            }
        }

        private static string contrario(string frase)
        {
            //se frase contiene CIAO (lo guardamo come se  fosse un vettore, infatti è un vettore di caratteri)
            //indice:           0123
            string s = "";
            //per risalire ad ogni singolo carattere si una indice: frase[indice]
            for(int i = frase.Length - 1; i >= 0; i--)
            {
                s += frase[i];
            }
            return s;
        }

    }
}
