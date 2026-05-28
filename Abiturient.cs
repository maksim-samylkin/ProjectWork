using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    class Abiturient
    {
        private string fio;
        private double avgGrade;
        private int achievements;
        private string date;

        public Abiturient(string fio, double avgGrade, int achievements, string date)
        {
            this.fio = fio;
            this.avgGrade = avgGrade;
            this.achievements = achievements;
            this.date = date;
        }

        public double AvgGrade => avgGrade;
        public int Achievements => achievements;
        public string Fio => fio;

        public static bool operator <(Abiturient a, Abiturient b)
        {
            if (a.avgGrade != b.avgGrade) return a.avgGrade < b.avgGrade;
            return a.achievements < b.achievements;
        }
        public static bool operator >(Abiturient a, Abiturient b)
        {
            if (a.avgGrade != b.avgGrade) return a.avgGrade > b.avgGrade;
            return a.achievements > b.achievements;
        }

        public void Print()
        {
            Console.WriteLine($"{fio}, балл{avgGrade}, достижения{achievements}, дата{date}");
        }
    }
}


