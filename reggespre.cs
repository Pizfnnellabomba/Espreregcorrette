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
        public string result(string input, string regex)
        {
            string res;
            Match results = Regex.Match(input, '@' + regex);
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
