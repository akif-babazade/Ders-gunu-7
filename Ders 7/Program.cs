using System;

namespace Ders_7
{
    class Program
    {
        static void Main(string[] args)
        {
            // Azərbaycan hərfləri düzgün görünsün deyə
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Tapşırıqları ayrı-ayrı yoxlamaq istəsən, lazımsız sətrin əvvəlinə // qoy
            Tapsiriq1();
            Tapsiriq2();
            Tapsiriq3();
            Tapsiriq4();
            Tapsiriq6();
            Tapsiriq7();
            Tapsiriq8();
            Tapsiriq9();
            Tapsiriq10();
            Tapsiriq11();
            Tapsiriq12();
            Tapsiriq13();
            Tapsiriq14();
        }

        // 1. Massivdəki elementləri faktorialına yüksəlt: {5, 4, 6} -> {120, 24, 720}
        static void Tapsiriq1()
        {
            Console.WriteLine("\n----- 1-ci tapşırıq -----");

            Console.Write("Massivin uzunluğu: ");
            int n = int.Parse(Console.ReadLine());
            int[] massiv = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write((i + 1) + "-ci ədəd: ");
                massiv[i] = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < n; i++)
            {
                long faktorial = 1;
                for (int j = 2; j <= massiv[i]; j++)
                {
                    faktorial = faktorial * j;
                }
                Console.Write(faktorial + " ");
            }
            Console.WriteLine();
        }

        // 2. Massivdən ən kiçik ədədi çıxar: {7, 12, 5, 8} -> {7, 12, 8}
        static void Tapsiriq2()
        {
            Console.WriteLine("\n----- 2-ci tapşırıq -----");

            Console.Write("Massivin uzunluğu: ");
            int n = int.Parse(Console.ReadLine());
            int[] massiv = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write((i + 1) + "-ci ədəd: ");
                massiv[i] = int.Parse(Console.ReadLine());
            }

            int min = massiv[0];
            for (int i = 1; i < n; i++)
            {
                if (massiv[i] < min)
                {
                    min = massiv[i];
                }
            }

            for (int i = 0; i < n; i++)
            {
                if (massiv[i] != min)
                {
                    Console.Write(massiv[i] + " ");
                }
            }
            Console.WriteLine();
        }

        // 3. Stringdə yalnız 1 dəfə işlənmiş ilk simvol: "kərtənkələ" -> 'r'
        static void Tapsiriq3()
        {
            Console.WriteLine("\n----- 3-cü tapşırıq -----");

            Console.Write("Yazı daxil edin: ");
            string yazi = Console.ReadLine();
            bool tapildi = false;

            for (int i = 0; i < yazi.Length; i++)
            {
                int say = 0;
                for (int j = 0; j < yazi.Length; j++)
                {
                    if (yazi[i] == yazi[j])
                    {
                        say++;
                    }
                }

                if (say == 1)
                {
                    Console.WriteLine("Nəticə: " + yazi[i]);
                    tapildi = true;
                    break;
                }
            }

            if (tapildi == false)
            {
                Console.WriteLine("1 dəfə işlənmiş simvol yoxdur.");
            }
        }

        // 4. N və M arasındakı palindrom ədədlər
        static void Tapsiriq4()
        {
            Console.WriteLine("\n----- 4-cü tapşırıq -----");

            Console.Write("N: ");
            int N = int.Parse(Console.ReadLine());
            Console.Write("M: ");
            int M = int.Parse(Console.ReadLine());

            for (int i = N; i <= M; i++)
            {
                int ededler = i;
                int ters = 0;

                while (ededler > 0)
                {
                    ters = ters * 10 + ededler % 10;
                    ededler = ededler / 10;
                }

                if (ters == i)
                {
                    Console.Write(i + " ");
                }
            }
            Console.WriteLine();
        }

        // 6. Ən çox təkrarlanan simvol və neçə dəfə təkrarlandığı
        static void Tapsiriq6()
        {
            Console.WriteLine("\n----- 6-cı tapşırıq -----");

            Console.Write("Yazı daxil edin: ");
            string yazi = Console.ReadLine();

            char eynCox = ' ';
            int maxSay = 0;

            for (int i = 0; i < yazi.Length; i++)
            {
                if (yazi[i] == ' ')
                {
                    continue;
                }

                int say = 0;
                for (int j = 0; j < yazi.Length; j++)
                {
                    if (yazi[i] == yazi[j])
                    {
                        say++;
                    }
                }

                if (say > maxSay)
                {
                    maxSay = say;
                    eynCox = yazi[i];
                }
            }

            Console.WriteLine("Simvol: " + eynCox + ", " + maxSay + " dəfə");
        }

        // 7. Yazıdan boşluqları silmək
        static void Tapsiriq7()
        {
            Console.WriteLine("\n----- 7-ci tapşırıq -----");

            Console.Write("Yazı daxil edin: ");
            string yazi = Console.ReadLine();
            string yeni = "";

            for (int i = 0; i < yazi.Length; i++)
            {
                if (yazi[i] != ' ')
                {
                    yeni = yeni + yazi[i];
                }
            }

            Console.WriteLine("Nəticə: " + yeni);
        }

        // 8. Yazılar siyahısında verilmiş hərfin sayı
        static void Tapsiriq8()
        {
            Console.WriteLine("\n----- 8-ci tapşırıq -----");

            Console.Write("Neçə yazı olacaq: ");
            int n = int.Parse(Console.ReadLine());
            string[] yazilar = new string[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write((i + 1) + "-ci yazı: ");
                yazilar[i] = Console.ReadLine();
            }

            Console.Write("Hansı hərf axtarılsın: ");
            char herf = char.Parse(Console.ReadLine());

            int say = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < yazilar[i].Length; j++)
                {
                    if (yazilar[i][j] == herf)
                    {
                        say++;
                    }
                }
            }

            Console.WriteLine("Nəticə: " + say);
        }

        // 9. Yazının əvvəlindəki boşluqları silmək
        static void Tapsiriq9()
        {
            Console.WriteLine("\n----- 9-cu tapşırıq -----");

            Console.Write("Yazı daxil edin: ");
            string yazi = Console.ReadLine();

            string yeni = yazi.TrimStart();

            Console.WriteLine("Nəticə: \"" + yeni + "\"");
        }

        // 10. İki ədəd üzərində əməliyyat (+, -, *, /)
        static void Tapsiriq10()
        {
            Console.WriteLine("\n----- 10-cu tapşırıq -----");

            Console.Write("Birinci ədəd: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("İkinci ədəd: ");
            double b = double.Parse(Console.ReadLine());

            string simvol;
            do
            {
                Console.Write("Simvol (+, -, *, /): ");
                simvol = Console.ReadLine();
            }
            while (simvol != "+" && simvol != "-" && simvol != "*" && simvol != "/");

            if (simvol == "+")
            {
                Console.WriteLine("Nəticə: " + (a + b));
            }
            else if (simvol == "-")
            {
                Console.WriteLine("Nəticə: " + (a - b));
            }
            else if (simvol == "*")
            {
                Console.WriteLine("Nəticə: " + (a * b));
            }
            else
            {
                if (b == 0)
                {
                    Console.WriteLine("Sıfıra bölmək olmaz.");
                }
                else
                {
                    Console.WriteLine("Nəticə: " + (a / b));
                }
            }
        }

        // 11. Yazıda A hərfi varmı?
        static void Tapsiriq11()
        {
            Console.WriteLine("\n----- 11-ci tapşırıq -----");

            Console.Write("Yazı daxil edin: ");
            string yazi = Console.ReadLine();
            bool var = false;

            for (int i = 0; i < yazi.Length; i++)
            {
                if (yazi[i] == 'A' || yazi[i] == 'a')
                {
                    var = true;
                    break;
                }
            }

            if (var)
            {
                Console.WriteLine("A hərfi var.");
            }
            else
            {
                Console.WriteLine("A hərfi yoxdur.");
            }
        }

        // 12. Yazıda neçə A hərfi var?
        static void Tapsiriq12()
        {
            Console.WriteLine("\n----- 12-ci tapşırıq -----");

            Console.Write("Yazı daxil edin: ");
            string yazi = Console.ReadLine();
            int say = 0;

            for (int i = 0; i < yazi.Length; i++)
            {
                if (yazi[i] == 'A' || yazi[i] == 'a')
                {
                    say++;
                }
            }

            Console.WriteLine("A hərfinin sayı: " + say);
        }

        // 13. Müsbət cüt ədədin kvadratı
        static void Tapsiriq13()
        {
            Console.WriteLine("\n----- 13-cü tapşırıq -----");

            int eded;
            do
            {
                Console.Write("Müsbət cüt ədəd daxil edin: ");
                eded = int.Parse(Console.ReadLine());
            }
            while (eded <= 0 || eded % 2 != 0);

            Console.WriteLine("Kvadratı: " + (eded * eded));
        }

        // 14. Təhsil növünə görə saat
        static void Tapsiriq14()
        {
            Console.WriteLine("\n----- 14-cü tapşırıq -----");

            Console.Write("Təhsil növü: ");
            string tehsil = Console.ReadLine();

            if (tehsil == "programming")
            {
                Console.WriteLine("400 saat");
            }
            else if (tehsil == "design")
            {
                Console.WriteLine("250 saat");
            }
            else if (tehsil == "system")
            {
                Console.WriteLine("200 saat");
            }
            else
            {
                Console.WriteLine("təhsil novu yanlisdir");
            }
        }
    }
}
﻿namespace Ders_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
