using System;

namespace Tumakov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1 и 2 и 3
            try
            {
                string god = Console.ReadLine();
                string data = Console.ReadLine();
                if (int.TryParse(god, out int year))
                {
                    if (year % 4 == 0 && (year % 400 == 0 || year % 100 != 0))
                    {
                        if (int.TryParse(data, out int result))
                        {
                            if (result >= 1 && result <= 366)
                            {
                                if (1 <= result && result <= 31)
                                {
                                    Console.WriteLine("Январь");
                                }
                                else if (32 <= result && result <= 60)
                                {
                                    Console.WriteLine("Февраль");
                                }
                                else if (61 <= result && result <= 91)
                                {
                                    Console.WriteLine("Март");
                                }
                                else if (91 <= result && result <= 121)
                                {
                                    Console.WriteLine("Апрель");
                                }
                                else if (122 <= result && result <= 152)
                                {
                                    Console.WriteLine("Май");
                                }
                                else if (153 <= result && result <= 182)
                                {
                                    Console.WriteLine("Июнь");
                                }
                                else if (183 <= result && result <= 213)
                                {
                                    Console.WriteLine("Июль");
                                }
                                else if (214 <= result && result <= 244)
                                {
                                    Console.WriteLine("Август");
                                }
                                else if (245 <= result && result <= 274)
                                {
                                    Console.WriteLine("Сентябрь");
                                }
                                else if (275 <= result && result <= 305)
                                {
                                    Console.WriteLine("Октябрь");
                                }
                                else if (306 <= result && result <= 335)
                                {
                                    Console.WriteLine("Ноябрь");
                                }
                                else if (336 <= result && result <= 366)
                                {
                                    Console.WriteLine("Декабрь");
                                }
                            }
                            else
                            {
                                throw new ArgumentException("Выход за диапозон");
                            }
                        }
                        else
                        {
                            throw new ArgumentException("Не число");
                        }
                    }
                    else
                    {
                        if (int.TryParse(data, out int result))
                        {
                            if (result >= 1 && result <= 365)
                            {
                                if (1 <= result && result <= 31)
                                {
                                    Console.WriteLine("Январь");
                                }
                                else if (32 <= result && result <= 59)
                                {
                                    Console.WriteLine("Февраль");
                                }
                                else if (60 <= result && result <= 90)
                                {
                                    Console.WriteLine("Март");
                                }
                                else if (91 <= result && result <= 120)
                                {
                                    Console.WriteLine("Апрель");
                                }
                                else if (121 <= result && result <= 151)
                                {
                                    Console.WriteLine("Май");
                                }
                                else if (152 <= result && result <= 181)
                                {
                                    Console.WriteLine("Июнь");
                                }
                                else if (182 <= result && result <= 212)
                                {
                                    Console.WriteLine("Июль");
                                }
                                else if (213 <= result && result <= 243)
                                {
                                    Console.WriteLine("Август");
                                }
                                else if (244 <= result && result <= 273)
                                {
                                    Console.WriteLine("Сентябрь");
                                }
                                else if (274 <= result && result <= 304)
                                {
                                    Console.WriteLine("Октябрь");
                                }
                                else if (305 <= result && result <= 334)
                                {
                                    Console.WriteLine("Ноябрь");
                                }
                                else if (335 <= result && result <= 365)
                                {
                                    Console.WriteLine("Декабрь");
                                }
                            }
                            else
                            {
                                throw new ArgumentException("Выход за диапозон");
                            }
                        }
                        else
                        {
                            throw new ArgumentException("Не число");
                        }
                    }
                }
                else
                {
                    throw new ArgumentException("Не число");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.ReadKey();
        }
    }
}
