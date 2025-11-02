using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Samkutxedi : Martkutxedi
    {
        private int fartobi;
        public int gverdi_3;

        public Samkutxedi(int gverdi_1, int gverdi_2, int gverdi_3) : base(gverdi_1, gverdi_2) 
        {
            this.gverdi_3 = gverdi_3;
        }

        public int Samkutxedis_Perimetri(int gverdi_1, int gverdi_2, int gverdi_3)
        {
            perimetri  = gverdi_3 + gverdi_2 + gverdi_1;
            return perimetri;
        }

        public int Samkutxedis_Fartobi(int gverdi_1, int gverdi_2, int gverdi_3)
        {
            fartobi = (gverdi_1 * gverdi_2) /2;
            return fartobi;
        }

    }
}
