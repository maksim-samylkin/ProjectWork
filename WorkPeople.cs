using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    static class Rabotosposobnost
    {
        public static int minAge = 18;
        public static int maxAge = 70;

        public static bool Proverka(People c)
        {
            return c.Age >= minAge && c.Age <= maxAge;
        }
    }
}
