using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Kvadrati
    {
        public int gverdi_1;
        private int fartobi;
        protected int perimetri;


        public Kvadrati(int gverdi_1)
        {
            this.gverdi_1 = gverdi_1;
        }

        public int Kvadratis_Fartobi(int gverdi_1)
        {
            fartobi = gverdi_1 * gverdi_1;
            return fartobi;
        }

        public int Kvadratis_Perimetri(int gverdi_1)
        {
            perimetri = gverdi_1 * 4;
            return perimetri;
        }


    }
}
