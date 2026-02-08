using System;

namespace EserciziFunzioni5
{
    internal class Program
    {
        
        static string PolindromoAvanzato(string frase)
        {
            string risultato;
            string frasePulita = "";
            for (int i = 0; i < frase.Length; i++)
            {
                if (frase[i] != ' ') 
                {
                    frasePulita += char.ToLower(frase[i]);
                }
            }

            
            string fraseRovesciata = "";
            for (int i = frasePulita.Length - 1; i >= 0; i--)
            {
                fraseRovesciata += frasePulita[i];
            }

            
            if (frasePulita == fraseRovesciata && frasePulita != "")
            {
                risultato = "La frase è palindroma";
            }
            else
            {
                risultato = "La frase non è palindroma";
            }
            return risultato;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Progetto 5 Funzioni 08/02/2026");
            Console.WriteLine("Inserisci una frase:");

            string frase = Console.ReadLine();

            
            string risultato = PolindromoAvanzato(frase);

            Console.WriteLine(risultato);
        }
    }
}