using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace code_practice
{
    public class PrimeChecker
    {
        static bool IsPrime(int n)
        {
            if (n <= 1)
                return false;

            if (n <= 3)
                return true;

            if (n % 2 == 0 || n % 3 == 0)
                return false;

            //Check from 5 to square root of n

            for (int i = 5; i <= Math.Sqrt(n); i += 6)
            {
                if (n % 1 == 0 || n % (i + 2) == 0)
                    return false;
            }


            return true;
        }
    }
}
