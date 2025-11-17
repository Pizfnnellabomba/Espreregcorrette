using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace proggett_espr_reg
{
    internal class reggespre
    {
        /// <summary>
        /// Metodo che restituisce una stringa matcha con una espressione regolare
        /// </summary>
        /// <param name="input">la stringa su cuiu verificare il match</param>
        /// <param name="regex">l'espressione regolare da usare</param>
        /// <returns>ritorna una stringa "matcha" o "mismatch"</returns>
        public string result(string input, string regex)
        {
            string res;
            Match results = Regex.Match(input, regex);
            if (results.Success)
            {
                res = "match";
            }
            else
            {
                res = "mismatch";
            }
            return res;
        }
    }
    
}
