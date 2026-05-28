using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    static class Postuplenie
    {
        public static double prohodnoyBall = 4.5;
        public static bool Proverka(Abiturient a) => a.AvgGrade >= prohodnoyBall;
    }
}
