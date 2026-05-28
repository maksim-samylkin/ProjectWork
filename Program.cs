using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("МАТРИЦА A умножение 2 на 2");
            Matrix A = new Matrix(2, 2);
            A[0, 0] = 1; A[0, 1] = 2;
            A[1, 0] = 3; A[1, 1] = 4;
            A.Print();

            Console.WriteLine("МАТРИЦА В умножение  2 на 2");
            Matrix B = new Matrix(2, 2);
            B[0, 0] = 2; B[0, 1] = 4;
            B[1, 0] = 6; B[1, 1] = 8;
            B.Print();

            Console.WriteLine("сложение а + b");
            (A + B).Print();

            Console.WriteLine("вычитание a - b");
            (A - B).Print();

            Console.WriteLine("матрицу а умножить на 2");
            (A * 2).Print();

            Console.WriteLine("6 умножить на матрицу а");
            (6 * A).Print();

            Console.WriteLine("матрицу а умножить на матрицу б");
            (A * B).Print();

            Console.WriteLine("матрица а + 5");
            (A + 5).Print();

            Console.WriteLine("матрица а - 10");
            (10 - A).Print();

            Console.WriteLine("Сравнение по сумме");
            Console.WriteLine($"A > B ? {A > B}");
            Console.WriteLine($"A < B ? {A < B}");

            Console.ReadLine();



            Console.WriteLine("Вариант 1 Абитуриенты");

            Console.Write("ФИО абитуриента 1: ");
            string f1 = Console.ReadLine();
            Console.Write("Средний балл: ");
            double b1 = double.Parse(Console.ReadLine());
            Console.Write("Баллы достижений: ");
            int d1 = int.Parse(Console.ReadLine());
            Console.Write("Дата подачи (любая строка): ");
            string dt1 = Console.ReadLine();
            Abiturient a1 = new Abiturient(f1, b1, d1, dt1);

            Console.Write("ФИО абитуриента 2: ");
            string f2 = Console.ReadLine();
            Console.Write("Средний балл: ");
            double b2 = double.Parse(Console.ReadLine());
            Console.Write("Баллы достижений: ");
            int d2 = int.Parse(Console.ReadLine());
            Console.Write("Дата подачи: ");
            string dt2 = Console.ReadLine();
            Abiturient a2 = new Abiturient(f2, b2, d2, dt2);

            Console.Write("ФИО абитуриента 3: ");
            string f3 = Console.ReadLine();
            Console.Write("Средний балл: ");
            double b3 = double.Parse(Console.ReadLine());
            Console.Write("Баллы достижений: ");
            int d3 = int.Parse(Console.ReadLine());
            Console.Write("Дата подачи: ");
            string dt3 = Console.ReadLine();
            Abiturient a3 = new Abiturient(f3, b3, d3, dt3);

            Console.WriteLine("\nСписок абитуриентов:");
            a1.Print(); a2.Print(); a3.Print();


            Console.WriteLine($"\n{a1.Fio} < {a2.Fio}? {a1 < a2}");
            Console.WriteLine($"{a1.Fio} > {a2.Fio}? {a1 > a2}");

            Console.WriteLine($"\nПроходной балл = {Postuplenie.prohodnoyBall}");
            Console.WriteLine($"{a1.Fio}: {(Postuplenie.Proverka(a1) ? "проходит" : "не проходит")}");
            Console.WriteLine($"{a2.Fio}: {(Postuplenie.Proverka(a2) ? "проходит" : "не проходит")}");
            Console.WriteLine($"{a3.Fio}: {(Postuplenie.Proverka(a3) ? "проходит" : "не проходит")}");


            Console.WriteLine("4 Вариант Cat");
            Console.Write("Кличка котика 1: ");
            string n1 = Console.ReadLine();
            Console.Write("Порода: ");
            string p1 = Console.ReadLine();
            Console.Write("Дата рождения: ");
            string dr1 = Console.ReadLine();
            Console.Write("Вес (кг): ");
            double w1 = double.Parse(Console.ReadLine());
            Cat k1 = new Cat(n1, p1, dr1, w1);

            Console.Write("Кличка котика 2: ");
            string n2 = Console.ReadLine();
            Console.Write("Порода: ");
            string p2 = Console.ReadLine();
            Console.Write("Дата рождения: ");
            string dr2 = Console.ReadLine();
            Console.Write("Вес (кг): ");
            double w2 = double.Parse(Console.ReadLine());
            Cat k2 = new Cat(n2, p2, dr2, w2);

            Console.Write("Кличка котика 3: ");
            string n3 = Console.ReadLine();
            Console.Write("Порода: ");
            string p3 = Console.ReadLine();
            Console.Write("Дата рождения: ");
            string dr3 = Console.ReadLine();
            Console.Write("Вес (кг): ");
            double w3 = double.Parse(Console.ReadLine());
            Cat k3 = new Cat(n3, p3, dr3, w3);

            Console.WriteLine("\nСписок котиков:");
            k1.Print(); k2.Print(); k3.Print();

            Console.WriteLine($"\n{k1.Name} < {k2.Name}? {k1 < k2}");
            Console.WriteLine($"{k1.Name} > {k2.Name}? {k1 > k2}");
            Console.WriteLine($"{k1.Name} * {k2.Name} = {k1 * k2}");
            Console.WriteLine($"{k2.Name} * {k3.Name} = {k2 * k3}");

            Console.WriteLine($"\n{k1.Name}: {VesCat.Proverka(k1)}");
            Console.WriteLine($"{k2.Name}: {VesCat.Proverka(k2)}");
            Console.WriteLine($"{k3.Name}: {VesCat.Proverka(k3)}");


            Console.WriteLine("5 Вариант люди");
            Console.Write("ФИО человека 1: "); string ch1 = Console.ReadLine();
            Console.Write("Пол: "); string pol1 = Console.ReadLine();
            Console.Write("Возраст: "); int v1 = int.Parse(Console.ReadLine());
            Console.Write("Цвет глаз: "); string gl1 = Console.ReadLine();
            People c1 = new People(ch1, pol1, v1, gl1);

            Console.Write("ФИО человека 2: "); string ch2 = Console.ReadLine();
            Console.Write("Пол: "); string pol2 = Console.ReadLine();
            Console.Write("Возраст: "); int v2 = int.Parse(Console.ReadLine());
            Console.Write("Цвет глаз: "); string gl2 = Console.ReadLine();
            People c2 = new People(ch2, pol2, v2, gl2);

            Console.Write("ФИО человека 3: "); string ch3 = Console.ReadLine();
            Console.Write("Пол: "); string pol3 = Console.ReadLine();
            Console.Write("Возраст: "); int v3 = int.Parse(Console.ReadLine());
            Console.Write("Цвет глаз: "); string gl3 = Console.ReadLine();
            People c3 = new People(ch3, pol3, v3, gl3);

            Console.WriteLine("\nСписок людей:");
            c1.Print(); c2.Print(); c3.Print();

            Console.WriteLine($"\nВероятный цвет глаз детей у {c1.Fio} и {c2.Fio}: {c1 + c2}");
            Console.WriteLine($"Вероятный цвет глаз детей у {c2.Fio} и {c3.Fio}: {c2 + c3}");

            Console.WriteLine($"\nРаботоспособность от 18 до 70 лет:");
            Console.WriteLine($"{c1.Fio}: {(Rabotosposobnost.Proverka(c1) ? "может работать" : "не может")}");
            Console.WriteLine($"{c2.Fio}: {(Rabotosposobnost.Proverka(c2) ? "может работать" : "не может")}");
            Console.WriteLine($"{c3.Fio}: {(Rabotosposobnost.Proverka(c3) ? "может работать" : "не может")}");


        }
    }
}
