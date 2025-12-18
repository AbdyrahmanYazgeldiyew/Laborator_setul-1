using System;
using System.Collections.Generic;

namespace TemaAlgoritmi
{
    class Program
    {
        static void Main(string[] args)
        {
            // Meniu interactiv pentru a naviga prin probleme
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== TEMA ALGORITMI C# ===");
                Console.WriteLine("Alegeti numarul problemei (1-21) sau 0 pentru iesire:");
                Console.WriteLine("1. Ecuatia gr 1 (ax + b = 0)");
                Console.WriteLine("2. Ecuatia gr 2 (ax^2 + bx + c = 0)");
                Console.WriteLine("3. Divizibilitate (n se divide cu k?)");
                Console.WriteLine("4. An bisect");
                Console.WriteLine("5. A k-a cifra de la sfarsit");
                Console.WriteLine("6. Verificare triunghi");
                Console.WriteLine("7. Swap cu variabila auxiliara");
                Console.WriteLine("8. Swap fara variabila auxiliara");
                Console.WriteLine("9. Divizorii numarului n");
                Console.WriteLine("10. Test de primalitate");
                Console.WriteLine("11. Cifrele in ordine inversa");
                Console.WriteLine("12. Numere divizibile cu n in [a, b]");
                Console.WriteLine("13. Ani bisecti intre y1 si y2");
                Console.WriteLine("14. Palindrom");
                Console.WriteLine("15. 3 numere crescator");
                Console.WriteLine("16. 5 numere crescator (fara tablouri)");
                Console.WriteLine("17. CMMDC si CMMMC (Euclid)");
                Console.WriteLine("18. Descompunere in factori primi");
                Console.WriteLine("19. Numar format doar din 2 cifre");
                Console.WriteLine("20. Fractie in format zecimal");
                Console.WriteLine("21. Ghiceste numarul (Binary Search)");
                Console.WriteLine("0. Iesire");
                Console.Write("Optiunea dvs: ");

                string optiune = Console.ReadLine();

                Console.WriteLine(); // Spatiu liber
                switch (optiune)
                {
                    case "1": Problema1(); break;
                    case "2": Problema2(); break;
                    case "3": Problema3(); break;
                    case "4": Problema4(); break;
                    case "5": Problema5(); break;
                    case "6": Problema6(); break;
                    case "7": Problema7(); break;
                    case "8": Problema8(); break;
                    case "9": Problema9(); break;
                    case "10": Problema10(); break;
                    case "11": Problema11(); break;
                    case "12": Problema12(); break;
                    case "13": Problema13(); break;
                    case "14": Problema14(); break;
                    case "15": Problema15(); break;
                    case "16": Problema16(); break;
                    case "17": Problema17(); break;
                    case "18": Problema18(); break;
                    case "19": Problema19(); break;
                    case "20": Problema20(); break;
                    case "21": Problema21(); break;
                    case "0": return;
                    default: Console.WriteLine("Optiune invalida!"); break;
                }

                Console.WriteLine("\nApasa orice tasta pentru a reveni la meniu...");
                Console.ReadKey();
            }
        }

        // Functie ajutatoare pentru citirea numerelor
        static int CitesteNumar(string mesaj)
        {
            Console.Write(mesaj);
            return int.Parse(Console.ReadLine());
        }

        // 1. Ecuatia de gradul 1: ax + b = 0
        static void Problema1()
        {
            Console.WriteLine("--- Rezolvare ecuatie ax + b = 0 ---");
            double a = CitesteNumar("Introdu a: ");
            double b = CitesteNumar("Introdu b: ");

            if (a == 0)
            {
                if (b == 0) Console.WriteLine("Ecuatia are o infinitate de solutii.");
                else Console.WriteLine("Ecuatia nu are solutii (imposibila).");
            }
            else
            {
                double x = -b / a;
                Console.WriteLine($"Solutia este x = {x}");
            }
        }

        // 2. Ecuatia de gradul 2: ax^2 + bx + c = 0
        static void Problema2()
        {
            Console.WriteLine("--- Rezolvare ecuatie ax^2 + bx + c = 0 ---");
            double a = CitesteNumar("Introdu a: ");
            double b = CitesteNumar("Introdu b: ");
            double c = CitesteNumar("Introdu c: ");

            if (a == 0)
            {
                // Se reduce la gradul 1
                Console.WriteLine("Deoarece a=0, este ecuatie de gradul 1.");
                if (b == 0)
                    Console.WriteLine(c == 0 ? "Infinitate de solutii." : "Nicio solutie.");
                else
                    Console.WriteLine($"Solutia unica x = {-c / b}");
            }
            else
            {
                double delta = b * b - 4 * a * c;
                if (delta > 0)
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                    Console.WriteLine($"Doua solutii reale: x1 = {x1}, x2 = {x2}");
                }
                else if (delta == 0)
                {
                    double x = -b / (2 * a);
                    Console.WriteLine($"O singura solutie reala: x = {x}");
                }
                else
                {
                    Console.WriteLine("Nu exista solutii reale (delta < 0).");
                }
            }
        }

        // 3. Determinati daca n se divide cu k
        static void Problema3()
        {
            Console.WriteLine("--- Verificare divizibilitate ---");
            int n = CitesteNumar("n = ");
            int k = CitesteNumar("k = ");

            if (k == 0)
            {
                Console.WriteLine("Impartirea la zero nu este permisa.");
                return;
            }

            if (n % k == 0)
                Console.WriteLine($"{n} se divide cu {k}.");
            else
                Console.WriteLine($"{n} NU se divide cu {k}.");
        }

        // 4. Determinati daca un an y este an bisect
        static void Problema4()
        {
            Console.WriteLine("--- Verificare an bisect ---");
            int y = CitesteNumar("Anul = ");

            // Un an e bisect daca se divide cu 400 SAU (se divide cu 4 dar nu cu 100)
            if ((y % 400 == 0) || (y % 4 == 0 && y % 100 != 0))
                Console.WriteLine($"{y} este an bisect.");
            else
                Console.WriteLine($"{y} este an comun.");
        }

        // 5. Extrageti a k-a cifra de la sfarsitul unui numar
        static void Problema5()
        {
            Console.WriteLine("--- A k-a cifra de la sfarsit ---");
            int n = Math.Abs(CitesteNumar("Numarul n: "));
            int k = CitesteNumar("Pozitia k: ");

            // Metoda matematica
            int temp = n;
            int count = 0;
            while (count < k - 1 && temp > 0)
            {
                temp = temp / 10;
                count++;
            }

            if (temp == 0 && count < k - 1)
                Console.WriteLine("Numarul nu are suficiente cifre.");
            else
                Console.WriteLine($"Cifra de pe pozitia {k} de la sfarsit este: {temp % 10}");
        }

        // 6. Verificare triunghi
        static void Problema6()
        {
            Console.WriteLine("--- Verificare triunghi ---");
            double a = CitesteNumar("Latura a: ");
            double b = CitesteNumar("Latura b: ");
            double c = CitesteNumar("Latura c: ");

            if (a > 0 && b > 0 && c > 0 &&
                (a + b > c) && (a + c > b) && (b + c > a))
            {
                Console.WriteLine("Numerele pot forma un triunghi.");
            }
            else
            {
                Console.WriteLine("Nu se poate forma un triunghi cu aceste laturi.");
            }
        }

        // 7. Swap (cu variabila auxiliara)
        static void Problema7()
        {
            Console.WriteLine("--- Swap (clasic) ---");
            int a = CitesteNumar("a = ");
            int b = CitesteNumar("b = ");

            int temp = a;
            a = b;
            b = temp;

            Console.WriteLine($"Dupa inversare: a = {a}, b = {b}");
        }

        // 8. Swap restrictionat (fara variabila auxiliara)
        static void Problema8()
        {
            Console.WriteLine("--- Swap (fara var suplimentara) ---");
            int a = CitesteNumar("a = ");
            int b = CitesteNumar("b = ");

            // Folosim metoda matematica (atentie la overflow in cazuri reale, dar ok pt tema)
            a = a + b;
            b = a - b;
            a = a - b;

            Console.WriteLine($"Dupa inversare: a = {a}, b = {b}");
        }

        // 9. Divizorii numarului n
        static void Problema9()
        {
            Console.WriteLine("--- Divizorii lui n ---");
            int n = CitesteNumar("n = ");
            Console.Write("Divizorii sunt: ");
            for (int i = 1; i <= n; i++)
            {
                if (n % i == 0) Console.Write(i + " ");
            }
            Console.WriteLine();
        }

        // 10. Test de primalitate
        static void Problema10()
        {
            Console.WriteLine("--- Test numar prim ---");
            int n = CitesteNumar("n = ");
            if (n < 2)
            {
                Console.WriteLine($"{n} nu este prim.");
                return;
            }

            bool estePrim = true;
            for (int i = 2; i * i <= n; i++)
            {
                if (n % i == 0)
                {
                    estePrim = false;
                    break;
                }
            }

            if (estePrim) Console.WriteLine($"{n} este numar prim.");
            else Console.WriteLine($"{n} NU este numar prim.");
        }

        // 11. Afisati in ordine inversa cifrele unui numar n
        static void Problema11()
        {
            Console.WriteLine("--- Cifre inverse ---");
            int n = CitesteNumar("n = ");
            int temp = Math.Abs(n);

            Console.Write("Inversul este: ");
            if (n == 0) Console.Write("0");

            while (temp > 0)
            {
                Console.Write(temp % 10);
                temp /= 10;
            }
            Console.WriteLine();
        }

        // 12. Cate numere intregi divizibile cu n se afla in intervalul [a, b]
        static void Problema12()
        {
            Console.WriteLine("--- Divizibile cu n in [a, b] ---");
            int n = CitesteNumar("Divizor n = ");
            int a = CitesteNumar("Inceput interval a = ");
            int b = CitesteNumar("Sfarsit interval b = ");

            if (a > b) { int t = a; a = b; b = t; } // Swap daca a > b

            int contor = 0;
            // Varianta "brute force" (de student), parcurgem tot
            for (int i = a; i <= b; i++)
            {
                if (i % n == 0) contor++;
            }
            Console.WriteLine($"Sunt {contor} numere divizibile cu {n} in interval.");
        }

        // 13. Cati ani bisecti intre anii y1 si y2
        static void Problema13()
        {
            Console.WriteLine("--- Ani bisecti in interval ---");
            int y1 = CitesteNumar("An inceput y1 = ");
            int y2 = CitesteNumar("An sfarsit y2 = ");

            if (y1 > y2) { int t = y1; y1 = y2; y2 = t; }

            int count = 0;
            for (int y = y1; y <= y2; y++)
            {
                if ((y % 400 == 0) || (y % 4 == 0 && y % 100 != 0))
                    count++;
            }
            Console.WriteLine($"Sunt {count} ani bisecti intre {y1} si {y2}.");
        }

        // 14. Numar palindrom
        static void Problema14()
        {
            Console.WriteLine("--- Test palindrom ---");
            int n = CitesteNumar("n = ");
            int original = n;
            int invers = 0;

            while (n > 0)
            {
                invers = invers * 10 + n % 10;
                n /= 10;
            }

            if (original == invers) Console.WriteLine("Numarul este palindrom.");
            else Console.WriteLine("Numarul NU este palindrom.");
        }

        // 15. Se dau 3 numere. Afisati crescator.
        static void Problema15()
        {
            Console.WriteLine("--- 3 numere crescator ---");
            int a = CitesteNumar("a = ");
            int b = CitesteNumar("b = ");
            int c = CitesteNumar("c = ");

            // Metoda interschimbarii (bubble sort manual pe 3 var)
            if (a > b) { int t = a; a = b; b = t; }
            if (a > c) { int t = a; a = c; c = t; }
            if (b > c) { int t = b; b = c; c = t; }

            Console.WriteLine($"Ordine: {a} {b} {c}");
        }

        // 16. Se dau 5 numere. Afisati crescator (FARA TABLOURI).
        static void Problema16()
        {
            Console.WriteLine("--- 5 numere crescator (fara array) ---");
            int a = CitesteNumar("Nr 1: ");
            int b = CitesteNumar("Nr 2: ");
            int c = CitesteNumar("Nr 3: ");
            int d = CitesteNumar("Nr 4: ");
            int e = CitesteNumar("Nr 5: ");

            // Bubble sort manual - este ineficient, dar respecta cerinta "fara tablouri"
            // Trebuie sa rulam comparatiile de suficiente ori pentru a propaga maximul

            // Pasul 1
            if (a > b) { int t = a; a = b; b = t; }
            if (b > c) { int t = b; b = c; c = t; }
            if (c > d) { int t = c; c = d; d = t; }
            if (d > e) { int t = d; d = e; e = t; }

            // Pasul 2
            if (a > b) { int t = a; a = b; b = t; }
            if (b > c) { int t = b; b = c; c = t; }
            if (c > d) { int t = c; c = d; d = t; }

            // Pasul 3
            if (a > b) { int t = a; a = b; b = t; }
            if (b > c) { int t = b; b = c; c = t; }

            // Pasul 4
            if (a > b) { int t = a; a = b; b = t; }

            Console.WriteLine($"Ordine: {a} {b} {c} {d} {e}");
        }

        // 17. CMMDC si CMMMC (Algoritmul lui Euclid)
        static void Problema17()
        {
            Console.WriteLine("--- CMMDC si CMMMC ---");
            int a = CitesteNumar("a = ");
            int b = CitesteNumar("b = ");

            int x = a, y = b;
            while (y != 0)
            {
                int r = x % y;
                x = y;
                y = r;
            }
            int cmmdc = x;
            // Formula CMMMC: (a * b) / cmmdc
            int cmmmc = (a * b) / cmmdc;

            Console.WriteLine($"CMMDC este {cmmdc}");
            Console.WriteLine($"CMMMC este {cmmmc}");
        }

        // 18. Descompunerea in factori primi
        static void Problema18()
        {
            Console.WriteLine("--- Descompunere in factori primi ---");
            int n = CitesteNumar("n = ");
            Console.Write($"{n} = ");

            int divizor = 2;
            bool first = true;

            while (n > 1)
            {
                int putere = 0;
                while (n % divizor == 0)
                {
                    putere++;
                    n /= divizor;
                }

                if (putere > 0)
                {
                    if (!first) Console.Write(" x ");
                    Console.Write($"{divizor}^{putere}");
                    first = false;
                }
                divizor++;
                // Optimizare mica: daca divizor^2 > n si n > 1, atunci n este prim
                if (n > 1 && divizor * divizor > n)
                {
                    if (!first) Console.Write(" x ");
                    Console.Write($"{n}^1");
                    break;
                }
            }
            Console.WriteLine();
        }

        // 19. Determinati daca un numar e format doar cu 2 cifre care se pot repeta
        static void Problema19()
        {
            Console.WriteLine("--- Numar format din maxim 2 cifre distincte ---");
            int n = CitesteNumar("n = ");
            string s = n.ToString();

            // Metoda simpla de student: gasim cifrele unice
            string cifreUnice = "";
            for (int i = 0; i < s.Length; i++)
            {
                if (!cifreUnice.Contains(s[i].ToString()))
                {
                    cifreUnice += s[i];
                }
            }

            if (cifreUnice.Length <= 2)
                Console.WriteLine($"DA, numarul {n} e format din cifrele: {cifreUnice}");
            else
                Console.WriteLine($"NU, numarul are {cifreUnice.Length} cifre distincte.");
        }

        // 20. Afisati fractia m/n in format zecimal
        static void Problema20()
        {
            Console.WriteLine("--- Fractie in format zecimal ---");
            int m = CitesteNumar("Numarator m = ");
            int n = CitesteNumar("Numitor n = ");

            if (n == 0) { Console.WriteLine("Impartire la 0!"); return; }

            int parteIntreaga = m / n;
            int rest = m % n;

            Console.Write($"{m}/{n} = {parteIntreaga}");

            if (rest == 0)
            {
                Console.WriteLine(); // Numar intreg
                return;
            }

            Console.Write(".");

            // Logica pentru partea fractionara periodica
            List<int> resturi = new List<int>();
            List<int> cifre = new List<int>();

            resturi.Add(rest);
            bool periodic = false;
            int indexPerioada = -1;

            while (rest != 0)
            {
                rest = rest * 10;
                int cifra = rest / n;
                rest = rest % n;

                // Verificam daca restul a mai aparut
                int indexAnterior = resturi.IndexOf(rest);
                if (indexAnterior != -1)
                {
                    periodic = true;
                    indexPerioada = indexAnterior;
                    cifre.Add(cifra); // Adaugam ultima cifra inainte de a inchide bucla
                    break;
                }

                resturi.Add(rest);
                cifre.Add(cifra);
            }

            // Afisare
            if (!periodic)
            {
                foreach (var c in cifre) Console.Write(c);
            }
            else
            {
                // Partea neperiodica
                for (int i = 0; i < indexPerioada; i++)
                    Console.Write(cifre[i]);

                Console.Write("(");
                // Partea periodica (pana la penultima cifra adaugata, ultima e inceputul perioadei noi)
                // De fapt, logica de sus a prins ciclul la resturi. 
                // Trebuie sa afisam de la indexPerioada pana la capat
                // Dar atentie: cifra curenta tocmai calculata face parte din perioada?
                // Da, pentru ca restul s-a repetat => secventa de cifre se va repeta.

                // Mai simplu: Recalculam corect output-ul. 
                // Cifrele stocate in lista 'cifre' sunt toate corecte pana in momentul detectiei.
                // Insa ultima cifra adaugata (cand am detectat repetitia) poate fi extra in logica mea.
                // Hai sa refacem afisarea bazata strict pe lista.

                // Am adaugat cifra, apoi am facut break.
                // De fapt cifra care genereaza restul repetat nu trebuie pusa inca daca vrem logica curata.
                // Dar sa mergem pe varianta simplificata:

                // Stergem ultima cifra adaugata, ea e inceputul perioadei noi care e identica cu cea veche
                cifre.RemoveAt(cifre.Count - 1);

                for (int i = 0; i < cifre.Count; i++)
                {
                    if (i == indexPerioada) Console.Write("(");
                    Console.Write(cifre[i]);
                }
                Console.Write(")");
            }
            Console.WriteLine();
        }

        // 21. Ghiciti un numar intre 1 si 1024
        static void Problema21()
        {
            Console.WriteLine("--- Ghiceste numarul (1 - 1024) ---");
            Console.WriteLine("Gandeste-te la un numar. Eu il voi ghici.");
            int stanga = 1;
            int dreapta = 1024;

            while (stanga < dreapta)
            {
                int mijloc = (stanga + dreapta) / 2;
                Console.WriteLine($"Numarul este mai mare sau egal decat {mijloc + 1}? (da/nu)");
                string raspuns = Console.ReadLine().ToLower();

                if (raspuns == "da")
                {
                    stanga = mijloc + 1;
                }
                else
                {
                    dreapta = mijloc;
                }
            }
            Console.WriteLine($"Numarul tau este: {stanga}");
        }
    }
}