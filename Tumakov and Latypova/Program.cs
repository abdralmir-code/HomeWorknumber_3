using System;
namespace Tumakov_and_Latypova
{
    class Program
    {
        static void Main()
        {
            // Задание номер 4.1
            Console.WriteLine("Задание номер 4.1");
            Console.WriteLine("Введите число от 1 до 365: ");
            string number1 = Console.ReadLine();
            if (int.TryParse(number1, out int number4) && number4 >= 1 && number4 <= 365)
            {
                int[] day = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
                string[] name_day = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь", "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
                if (number4 <= day[0])
                {
                    Console.WriteLine(number4 + " " + name_day[0]);
                }
                else if ((day[0] <= number4) && (number4 <= (day[0] + day[1])))
                {
                    Console.WriteLine((number4 - 31) + " " + name_day[1]);
                }
                else if (((day[0] + day[1]) <= number4) && number4 <= (day[0] + day[1] + day[2]))
                {
                    Console.WriteLine(number4 - 59 + " " + name_day[2]);
                }
                else if (((day[0] + day[1] + day[2]) <= number4) && (number4 <= (day[0] + day[1] + day[2] + day[3])))
                {
                    Console.WriteLine(number4 - 90 + " " + name_day[3]);
                }
                else if (((day[0] + day[1] + day[2] + day[3]) <= number4) && (number4 <= (day[0] + day[1] + day[2] + day[3] + day[4])))
                {
                    Console.WriteLine(number4 - 120 + " " + name_day[4]);
                }
                else if (((day[0] + day[1] + day[2] + day[3] + day[4]) <= number4) && (number4 <= (day[0] + day[1] + day[2] + day[3] + day[4] + day[5])))
                {
                    Console.WriteLine(number4 - 151 + " " + name_day[5]);
                }
                else if (((day[0] + day[1] + day[2] + day[3] + day[4] + day[5]) <= number4) && (number4 <= (day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6])))
                {
                    Console.WriteLine(number4 - 181 + " " + name_day[6]);
                }
                else if (((day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6]) <= number4) && (number4 <= (day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7])))
                {
                    Console.WriteLine(number4 - 212 + " " + name_day[7]);
                }
                else if (((day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7]) <= number4) && (number4 <= (day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7] + day[8])))
                {
                    Console.WriteLine(number4 - 243 + " " + name_day[8]);
                }
                else if (((day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7] + day[8]) <= number4) && (number4 <= (day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7] + day[8] + day[9])))
                {
                    Console.WriteLine(number4 - 273 + " " + name_day[9]);
                }
                else if (((day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7] + day[8] + day[9]) <= number4) && (number4 <= (day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7] + day[8] + day[9] + day[10])))
                {
                    Console.WriteLine(number4 - 304 + " " + name_day[10]);
                }
                else if (((day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7] + day[8] + day[9] + day[10]) <= number4) && (number4 <= (day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7] + day[8] + day[9] + day[10] + day[11])))
                {
                    Console.WriteLine(number4 - 334 + " " + name_day[11]);
                }

            }



            // Задание номер 4.2
            try
            {
                Console.WriteLine("Задание номер 4.2");
                Console.WriteLine("Упражнение 1");
                Console.WriteLine("Введите число от 1 до 365: ");
                string number3 = Console.ReadLine();

                if (int.TryParse(number3, out int number7) && number7 < 1)
                    Console.WriteLine("Неверно введённые данные");
                else if (number7 > 365)
                {
                    Console.WriteLine("Неверно введённые данные");
                }
                if (int.TryParse(number3, out int number2) && number2 >= 1 && number2 <= 365)
                {
                    int[] days = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
                    string[] name_days = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь", "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
                    if (number2 <= days[0])
                    {
                        Console.WriteLine(number2 + " " + name_days[0]);
                    }
                    else if ((days[0] <= number2) && (number2 <= (days[0] + days[1])))
                    {
                        Console.WriteLine((number2 - 31) + " " + name_days[1]);
                    }
                    else if (((days[0] + days[1]) <= number2) && number2 <= (days[0] + days[1] + days[2]))
                    {
                        Console.WriteLine(number2 - 59 + " " + name_days[2]);
                    }
                    else if (((days[0] + days[1] + days[2]) <= number2) && (number2 <= (days[0] + days[1] + days[2] + days[3])))
                    {
                        Console.WriteLine(number2 - 90 + " " + name_days[3]);
                    }
                    else if (((days[0] + days[1] + days[2] + days[3]) <= number2) && (number2 <= (days[0] + days[1] + days[2] + days[3] + days[4])))
                    {
                        Console.WriteLine(number2 - 120 + " " + name_days[4]);
                    }
                    else if (((days[0] + days[1] + days[2] + days[3] + days[4]) <= number2) && (number2 <= (days[0] + days[1] + days[2] + days[3] + days[4] + days[5])))
                    {
                        Console.WriteLine(number2 - 151 + " " + name_days[5]);
                    }
                    else if (((days[0] + days[1] + days[2] + days[3] + days[4] + days[5]) <= number2) && (number2 <= (days[0] + days[1] + days[2] + days[3] + days[4] + days[5] + days[6])))
                    {
                        Console.WriteLine(number2 - 181 + " " + name_days[6]);
                    }
                    else if (((days[0] + days[1] + days[2] + days[3] + days[4] + days[5] + days[6]) <= number2) && (number2 <= (days[0] + days[1] + days[2] + days[3] + days[4] + days[5] + days[6] + days[7])))
                    {
                        Console.WriteLine(number2 - 212 + " " + name_days[7]);
                    }
                    else if (((days[0] + days[1] + days[2] + days[3] + days[4] + days[5] + days[6] + days[7]) <= number2) && (number2 <= (days[0] + days[1] + days[2] + days[3] + days[4] + days[5] + days[6] + days[7] + days[8])))
                    {
                        Console.WriteLine(number2 - 243 + " " + name_days[8]);
                    }
                    else if (((days[0] + days[1] + days[2] + days[3] + days[4] + days[5] + days[6] + days[7] + days[8]) <= number2) && (number2 <= (days[0] + days[1] + days[2] + days[3] + days[4] + days[5] + days[6] + days[7] + days[8] + days[9])))
                    {
                        Console.WriteLine(number2 - 273 + " " + name_days[9]);
                    }
                    else if (((days[0] + days[1] + days[2] + days[3] + days[4] + days[5] + days[6] + days[7] + days[8] + days[9]) <= number2) && (number2 <= (days[0] + days[1] + days[2] + days[3] + days[4] + days[5] + days[6] + days[7] + days[8] + days[9] + days[10])))
                    {
                        Console.WriteLine(number2 - 304 + " " + name_days[10]);
                    }
                    else if (((days[0] + days[1] + days[2] + days[3] + days[4] + days[5] + days[6] + days[7] + days[8] + days[9] + days[10]) <= number2) && (number2 <= (days[0] + days[1] + days[2] + days[3] + days[4] + days[5] + days[6] + days[7] + days[8] + days[9] + days[10] + days[11])))
                    {
                        Console.WriteLine(number2 - 334 + " " + name_days[11]);
                    }

                }
            }
            catch (Exception)
            {

            }

            // Задание номер 4.3
            try
            {
                Console.WriteLine("Задание номер 4.3");
                Console.WriteLine("Введите число от 1 до 365: ");
                string number8 = Console.ReadLine();
                Console.WriteLine("Введите год: ");
                string year = Console.ReadLine();
                if (int.TryParse(number8, out int number9) && int.TryParse(year, out int yearNum) && number9 >= 1 && number9 <= 365)
                {
                    // Проверка на високосный год
                    bool isLeapYear = (yearNum % 4 == 0 && yearNum % 100 != 0) || (yearNum % 400 == 0);

                    int[] day = { 31, isLeapYear ? 29 : 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
                    string[] name_day = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь", "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
                    if (number9 <= day[0])
                    {
                        Console.WriteLine(number9 + " " + name_day[0]);
                    }
                    else if ((day[0] <= number9) && (number9 <= (day[0] + day[1])))
                    {
                        Console.WriteLine((number9 - 31) + " " + name_day[1]);
                    }
                    else if (((day[0] + day[1]) <= number9) && number9 <= (day[0] + day[1] + day[2]))
                    {
                        Console.WriteLine(number9 - (isLeapYear ? 60 : 59) + " " + name_day[2]);
                    }
                    else if (((day[0] + day[1] + day[2]) <= number9) && (number9 <= (day[0] + day[1] + day[2] + day[3])))
                    {
                        Console.WriteLine(number9 - (isLeapYear ? 91 : 90) + " " + name_day[3]);
                    }
                    else if (((day[0] + day[1] + day[2] + day[3]) <= number9) && (number9 <= (day[0] + day[1] + day[2] + day[3] + day[4])))
                    {
                        Console.WriteLine(number9 - (isLeapYear ? 121 : 120) + " " + name_day[4]);
                    }
                    else if (((day[0] + day[1] + day[2] + day[3] + day[4]) <= number9) && (number9 <= (day[0] + day[1] + day[2] + day[3] + day[4] + day[5])))
                    {
                        Console.WriteLine(number9 - (isLeapYear ? 152 : 151) + " " + name_day[5]);
                    }
                    else if (((day[0] + day[1] + day[2] + day[3] + day[4] + day[5]) <= number9) && (number9 <= (day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6])))
                    {
                        Console.WriteLine(number9 - (isLeapYear ? 182 : 181) + " " + name_day[6]);
                    }
                    else if (((day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6]) <= number9) && (number9 <= (day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7])))
                    {
                        Console.WriteLine(number9 - (isLeapYear ? 213 : 212) + " " + name_day[7]);
                    }
                    else if (((day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7]) <= number9) && (number9 <= (day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7] + day[8])))
                    {
                        Console.WriteLine(number9 - (isLeapYear ? 244 : 243) + " " + name_day[8]);
                    }
                    else if (((day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7] + day[8]) <= number9) && (number9 <= (day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7] + day[8] + day[9])))
                    {
                        Console.WriteLine(number9 - (isLeapYear ? 274 : 273) + " " + name_day[9]);
                    }
                    else if (((day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7] + day[8] + day[9]) <= number9) && (number9 <= (day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7] + day[8] + day[9] + day[10])))
                    {
                        Console.WriteLine(number9 - (isLeapYear ? 305 : 304) + " " + name_day[10]);
                    }
                    else if (((day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7] + day[8] + day[9] + day[10]) <= number9) && (number9 <= (day[0] + day[1] + day[2] + day[3] + day[4] + day[5] + day[6] + day[7] + day[8] + day[9] + day[10] + day[11])))
                    {
                        Console.WriteLine(number9 - (isLeapYear ? 335 : 334) + " " + name_day[11]);
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: введены некорректные данные");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Произошла ошибка: " + ex.Message);
            }

            // Задание номер 1
            Console.WriteLine("Задание номер 1");
            int[] numbers = new int[10];
            Console.WriteLine("Введите 10 чисел:");
            for (int i = 0; i < 10; i++)
            {
                numbers[i] = int.Parse(Console.ReadLine());
            }
            bool is_poryadok = true;
            for (int i = 0; i < 9; i++)
            {
                if (numbers[i] >= numbers[i + 1])
                {
                    is_poryadok = false;
                    Console.WriteLine("Последовательность не возрастает");
                    Console.WriteLine($"Порядковый номер нарушающего числа: {i + 2}");
                    break;
                }
            }
            if (is_poryadok)
            {
                Console.WriteLine("Последовательность упорядочена по возрастанию");
            }

            // Задание номер 2
            try
            {
                Console.WriteLine("Задание номер 2");
                Console.WriteLine("Введите число k, где k принадлежит [6; 14] : ");
                string string1 = Console.ReadLine();
                if ((int.TryParse(string1, out int k)) && (k == 6))
                {
                    Console.WriteLine("Достоинство: шестёрка");
                }
                else if (k == 7)
                {
                    Console.WriteLine("Достоинство: семёрка");
                }
                else if (k == 8)
                {
                    Console.WriteLine("Достоинство: восьмёрка");
                }
                else if (k == 9)
                {
                    Console.WriteLine("Достоинство: девятка ");
                }
                else if (k == 10)
                {
                    Console.WriteLine("Достоинство: десятка");
                }
                else if (k == 11)
                {
                    Console.WriteLine("Достоинство: валет");
                }
                else if (k == 12)
                {
                    Console.WriteLine("Достоинство: дама ");
                }
                else if (k == 13)
                {
                    Console.WriteLine("Достоинство: король");
                }
                else if (k == 14)
                {
                    Console.WriteLine("Достоинство: туз");
                }
            }
            catch
            {

            }
            // Задание номер 3
            Console.WriteLine("Введите строку: ");
            string string2 = Console.ReadLine();
            string2 = string2.ToLower();
            if (string2 == "jabroni")
            {
                Console.WriteLine("Patron Tequila");
            }
            else if (string2 == "school counselor")
            {
                Console.WriteLine("Anything with Alcohol");
            }
            else if (string2 == "programmer")
            {
                Console.WriteLine("Hipster Craft Beer");
            }
            else if (string2 == "bike gang member")
            {
                Console.WriteLine("Moonshine");
            }
            else if (string2 == "politician")
            {
                Console.WriteLine("Your tax dollars");
            }
            else if (string2 == "rapper")
            {
                Console.WriteLine("Cristal");
            }
            else
            {
                Console.WriteLine("Beer");
            }
            // Задание номер 4
        Console.WriteLine("Задание номер 4");
            Console.Write("Введите номер дня недели (1-7): ");
            string number_day = Console.ReadLine();

            if (int.TryParse(number_day, out int number_day2) && number_day2 >= 1 && number_day2 <= 7)
            {
                DaysOfWeek day = (DaysOfWeek)number_day2;
                Console.WriteLine($"День недели: {day}");
            }
            else
            {
                Console.WriteLine("Некорректные данные");
            }
            // Задание номер 5
            Console.WriteLine("Задание номер 5");
            string[] toys = new string[] { "Teddy bear", "Barbie doll", "Car", "Hello Kitty", "Doll", "Barbie doll" };
            int bag = 0;
            foreach (string toy in toys)
            {
                if (toy == "Hello Kitty" || toy == "Barbie doll")
                {
                    bag++;
                }
            }
            Console.WriteLine($"В сумке {bag} кукол.");


        }







    }

    public enum DaysOfWeek
    {
    }
}


