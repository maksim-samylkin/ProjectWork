using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    static class VesCat
    {
        public static double maliy = 1;
        public static double sredniy = 3;
        public static double bolshoy = 5;

        public static string Proverka(Cat k)
        {
            double w = k.Weight;
            if (w < maliy) return "Котик очень худой";
            if (w < sredniy) return "Котик худой";
            if (w < bolshoy) return "Котик полноват";
            return "Котик полный";
        }
    }
}
