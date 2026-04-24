using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operatorok
{
    internal class Program
    {

        public class Adatok
        {
            public int Elso, Harmadik;
            public string Tipusok;
        }

        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader("kifejezesek.txt", Encoding.UTF8, false);
            List<Adatok> lista = new List<Adatok>();
            while (!sr.EndOfStream)
            {
                Adatok sor = new Adatok();
                string[] file = sr.ReadLine().Split(' ');
                sor.Elso = int.Parse(file[0]);
                sor.Tipusok = file[1];
                sor.Harmadik = int.Parse(file[2]);
                lista.Add(sor);
            }
            sr.Close();

            Console.WriteLine($"2. feladat: Kifejezések száma: {lista.Count()}");


            int szazalek = 0;
            foreach (var item in lista)
            {
                if (item.Tipusok == "mod")
                {
                    szazalek++;
                }
            }
            Console.WriteLine($"3. feladat: Kifejezések maradékos osztással: {szazalek}");



            bool vane = false;

            foreach (var item in lista)
            {
                if (item.Elso % 10 == 0)
                {
                    if (item.Harmadik % 10 == 0)
                    {
                        vane = true;
                    }

                }
            }
            if (vane)
            {
                Console.WriteLine("4. feladat: Van ilyen kifejezés!");
            }
            else
            {
                Console.WriteLine("4. feladat: Nincs ilyen kifejezés!");
            }



            int mod = 0;
            int per = 0;
            int div = 0;
            int minusz = 0;
            int csillag = 0;
            int plusz = 0;

            foreach (var item in lista)
            {
                if (item.Tipusok == "mod")
                {
                    mod++;
                }


                else if (item.Tipusok == "/")
                {
                    per++;
                }
                else if (item.Tipusok == "div")
                {
                    div++;
                }
                else if (item.Tipusok == "-")
                {
                    minusz++;
                }
                else if (item.Tipusok == "*")
                {
                    csillag++;
                }
                else if (item.Tipusok == "+")
                {
                    plusz++;
                }
            }
            Console.WriteLine($"5.feladat: Sztatisztika \t\n\t mod -> {mod} db \n\t / -> {per} db \n\t div -> {div} db \n\t - -> {minusz} db \n\t * -> {csillag} db \n\t + -> {plusz} db \n\t");





            // SZAR LETT
            //Console.Write("5. feladat: ");
            //Dictionary<string, int> statisztika = new Dictionary<string, int>();
            //foreach (var item in lista)
            //{
            //    if (statisztika.ContainsKey(item.Tipusok))
            //    {
            //        statisztika[item.Tipusok]++;
            //    }
            //    else
            //    {
            //        statisztika[item.Tipusok] = 1;
            //    }

            //}

            //foreach (var item in statisztika)
            //{
            //    Console.WriteLine($"\t {item.Key} -> {item.Value}");
            //}



           

            string bemenet = "";
            do
            {
                Console.Write("Kérek egy kifejezést: ");
                bemenet = Console.ReadLine();
                if (bemenet != "vége")
                {
                string eredmeny = KifejezesErteke(bemenet);
                Console.WriteLine(eredmeny);
                }

            } while (bemenet != "vége");

            EredmenyekFajlba();
            Console.WriteLine("eredmenyek.txt elkészült.");
        }

        static string KifejezesErteke(string input)
        {
            string[] adat = input.Split(' ');
            int elso = int.Parse(adat[0]);
            string muvelet = adat[1];
            int masodik = int.Parse(adat[2]);
            try
            {
               

                switch (muvelet)
                {
                    case "+":
                        return $"{elso} + {masodik} = " + (elso + masodik).ToString();
                    case "-":
                        return $"{elso} - {masodik} = " + (elso - masodik).ToString();
                    case "*":
                        return $"{elso} * {masodik} = " + (elso * masodik).ToString();
                    case "/":
                        if (masodik == 0)
                        {
                            return "Egyéb hiba!";
                        }
                        return $"{elso} / {masodik} = " + (elso / masodik).ToString();
                    case "div":
                        if (masodik == 0)
                        {
                            return "Egyéb hiba!";
                        }
                        return $"{elso} / {masodik} = " + (elso / masodik).ToString();
                    case "mod":
                        if (masodik == 0)
                        {
                            return $"{elso} {muvelet} {masodik} = " + "Egyéb hiba!";
                        }
                        return $"{elso} % {masodik} = " + (elso % masodik).ToString();
                    default:
                        return $"{elso} {muvelet} {masodik} = " +  "Hibás operátor!";
                }

            }
            catch
            {
                return $"{elso} {muvelet} {masodik} = " + "Egyéb hiba!";
            }

        }
        static void EredmenyekFajlba()
        {
            string[] sorok = File.ReadAllLines("kifejezesek.txt");
            using (StreamWriter sw = new StreamWriter("eredmenyek.txt"))
            {
                foreach (string sor in sorok)
                {
                    string eredmeny = KifejezesErteke(sor);
                    sw.WriteLine($"{eredmeny}");
                }
            }
        }
       

    }
}
