using System;
using System.Collections.Generic;
using System.Text;

namespace footgolf
{
    internal class bajnoksagok
    {
        public bajnoksagok(string nev, string nem, string egyesulet, int[] pontszamok)
        {
            this.nev = nev;
            this.nem = nem;
            this.egyesulet = egyesulet;
            this.pontszamok = pontszamok;
        }

        public string nev { get; set; }
        public string nem { get; set; }
        public string egyesulet { get; set; }
        public int[] pontszamok { get; set; }


    }
}
