using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proggett_espr_reg
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("inserisci la stringa");
            string input=Console.ReadLine();
            Console.WriteLine("inserisci l'espressione regolare");
            string espreg=Console.ReadLine();
            reggespre reggespre = new reggespre();
            string res = reggespre.result(input, espreg);
            Console.WriteLine("la stringa che hai unserito fa: " + res );
            Console.ReadKey();
        }
    }
}
