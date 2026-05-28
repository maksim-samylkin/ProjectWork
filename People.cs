using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class People
    {
        private string fio;
        private string pol;
        private int age;
        private string eyeColor;

        public People(string fio, string pol, int age, string eyeColor)
        {
            this.fio = fio;
            this.pol = pol;
            this.age = age;
            this.eyeColor = eyeColor;
        }

        public int Age => age;
        public string EyeColor => eyeColor;
        public string Fio => fio;

        public static string operator +(People a, People b)
        {
            string c1 = a.eyeColor.ToLower();
            string c2 = b.eyeColor.ToLower();

            if (c1 == "карие" && c2 == "карие") return "карие";
            if (c1 == "зеленые" && c2 == "карие") return "карие";
            if (c1 == "карие" && c2 == "зеленые") return "карие";
            if (c1 == "голубые" && c2 == "карие") return "карие";
            if (c1 == "карие" && c2 == "голубые") return "карие";
            if (c1 == "зеленые" && c2 == "зеленые") return "зеленые";
            if (c1 == "зеленые" && c2 == "голубые") return "голубые";
            if (c1 == "голубые" && c2 == "зеленые") return "голубые";
            if (c1 == "голубые" && c2 == "голубые") return "голубые";
            return "неизвестно";
        }

        public void Print()
        {
            Console.WriteLine($"{fio}, {pol}, {age} лет, глаза {eyeColor}");
        }
    }
}
