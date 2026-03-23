using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace haromszogKezelo
{
    internal class Haromszog
    {
        public int aOldal { get; set; }
        public int bOldal { get; set; }
        public int cOldal { get; set; }

        public Haromszog(int aOldal, int bOldal, int cOldal)
        {
            this.aOldal = aOldal;
            this.bOldal = bOldal;
            this.cOldal = cOldal;
        }

        public int Kerulet()
        {
            return aOldal+bOldal+cOldal;
        }

        public double Terulet()
        {
            double S = (aOldal+bOldal+cOldal)/2;
            return Math.Sqrt(S*(S-aOldal)*(S-bOldal)*(S-cOldal));
        }

        public bool haromszogE()
        {
            if (aOldal + bOldal>cOldal && aOldal+cOldal>bOldal && bOldal+cOldal>aOldal)
                return true;
            else return false;
        }

        public string haromszogTipusa()
        {
            int[] oldalak = { aOldal, bOldal, cOldal };
            Array.Sort(oldalak);

            if (aOldal == bOldal || bOldal == cOldal || aOldal == cOldal)
            {
                return "A háromszög egyenlőszárú";
            }
            else if (aOldal == bOldal && bOldal == cOldal)
            {
                return "A háromszög szabályos";
            }
            else if (Math.Pow(oldalak[2], 2) == Math.Pow(oldalak[1], 2) + Math.Pow(oldalak[0], 2))
            {
                return "A háromszög derékszögű";
            }
            else return "Általános háromszög";
        }
    }
}
