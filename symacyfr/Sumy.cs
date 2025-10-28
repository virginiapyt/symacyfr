using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace symacyfr
{
    public class Sumy
    {
        public static int SumaCyfr(int n)
        {
            int suma = 0;
            while (n > 0)
            {
                int r = n % 10;
                suma+= r;
                n = n / 10;
            }
            return suma;
        }

        public static int SumaCyfrNieparzystych(int n)
        {
            int suma = 0;
            while (n > 0)
            {
                int r = n % 10;
                if (r % 2 == 1)
                {
                    suma += r;
                }
                
                n = n / 10;
            }
            return suma;
        }

        public static int NieparzystySkrot(int n)
        {
            int wynik = 0;
            int mnoznik = 1;
            while (n > 0)
            {
                int r = n % 10;
                if (r % 2 == 1)
                {
                    wynik += r * mnoznik ;
                    mnoznik *= 10;
                }

                n = n / 10;
            }
            return wynik;
        }

    }
}
