using System;
using D.Enum;

namespace D
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            int[] posl=new int[] {1, 2, 3, 4, 5, 6, 7, 1, 9, 10};
            bool f = false;
            int k = 0;
            for (int i = 0; i < posl.Length-1; i++)
            {
                if (posl[i] > posl[i + 1])
                {
                    f = true;
                    k = i;
                    break;
                }

            }
            if (f==false)
            {
                Console.WriteLine("Норм");
            }
            else
            {
                Console.WriteLine(k);
            }
            //2
            try
            {
                string vvod = Console.ReadLine();
                int[] chi = new int[] { 6, 7, 8, 9, 10, 11, 12, 13, 14 };
                string[] kart = new string[] { "шестерка", "семерка", "восьмерка", "девятка",
                "десятка", "валет", "дама", "король", "туз" };
                for (int i = 0; i < chi.Length; i++)
                {
                    if (int.TryParse(vvod, out int znach))
                    {
                        if (chi[i] == znach && znach>=4 && 16>=znach)
                        {
                            Console.WriteLine(kart[i]);
                            break;
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Программа завершена.");
            }
            //3
            string go= Console.ReadLine();
            string[] naz = new string[] {"Patron Tequlla", "Anything with Alcohol",
                "Hipster Craft Beer","Moonshine", "Your tax dollars", "Cristal"};
            string[] ved = new string[] {"Jabroni", "School Counselor","Programmer",
                "Bike Gang Member","Politican", "Rapper"};
            bool f1 = true;
            for(int i=0; i<ved.Length; i++)
            {
                string go1= go.ToLower();
                char firstChar = char.ToUpper(go1[0]);
                string result = firstChar + go1.Substring(1);
                if (ved[i]==result)
                {
                    Console.WriteLine(naz[i]);
                    f1 = false;
                }
            }
            if (f1 == true)
            {
                Console.WriteLine("Beer");
            }
            //4
            string num=Console.ReadLine();
            if (int.TryParse(num, out int num2))
            {
                if (num2 <= 7 && num2 >= 1)
                {
                    Week day = (Week)num2;
                    Console.WriteLine(day);
                }
            }
            //5
            int count = 0;
            string[] sumk = new string[] { "Hello Kitty", "Barbie doll", "Hello Kitty", "Ball" };
            foreach (string s in sumk)
            {
                if (s== "Hello Kitty" || s== "Barbie doll")
                {
                    count++;
                }
            }
            Console.WriteLine(count);
            Console.ReadKey();

        }
    }
}
