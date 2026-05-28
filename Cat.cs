using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class Cat
    {
        private string name;
        private string breed;
        private string birth;
        private double weight;

        public Cat(string name, string breed, string birth, double weight)
        {
            this.name = name;
            this.breed = breed;
            this.birth = birth;
            this.weight = weight;
        }

        public double Weight => weight;
        public string Name => name;
        public string Breed => breed;

        public static bool operator <(Cat a, Cat b) => a.weight < b.weight;
        public static bool operator >(Cat a, Cat b) => a.weight > b.weight;

        public static string operator *(Cat a, Cat b)
        {
            if (a.breed == b.breed) return "возможно";
            else return "невозможна";
        }

        public void Print()
        {
            Console.WriteLine($"{name}, порода {breed}, вес={weight}кг, дата рожд.{birth}");
        }
    }
}

