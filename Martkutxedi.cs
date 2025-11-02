using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Martkutxedi : Kvadrati
    {
        public int gverdi_2;

        private int fartobi;

        public Martkutxedi(int gverdi_1,int gverdi_2) : base(gverdi_1)
        {
            this.gverdi_2 = gverdi_2;
        }

        public int Martkutxedis_Perimetri(int gverdi_2, int gverdi_1)
        {
            perimetri = (gverdi_1 + gverdi_2);
            return perimetri;
        }

        public int Martkutxedis_Fartobi(int gverdi_2, int gverdi_1)
        {
            fartobi = (gverdi_1 + gverdi_2) * 2;
            return fartobi;
        }
 

        

    }
}
