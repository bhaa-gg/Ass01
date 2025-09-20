using System;

namespace Ass01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  q1
            //Console.Write("Enter N1 : ");
            //int.TryParse(Console.ReadLine(), out int n1);
            //Console.Write($"The Enterd Num is {n1}");
            #endregion

            #region  q2
            //string str = "Hello, World!";
            //int.TryParse(str , out int NS);
            //Console.Write($"Converted Str {NS}");
            //// Output: Converted Str 0 (because conversion fails)
            #endregion


            #region  q3
            //double n1D = 0.1;
            //double n2D = 0.2;
            //double sumD =n1D + n2D;
            //Console.WriteLine($"Sum of {n1D} and {n2D} is {sumD}");

            //decimal n1M = 0.1m;
            //decimal n2M = 0.2m;
            //decimal sumM = n1M + n2M;
            //Console.WriteLine($"Sum of {n1M} and {n2M} is {sumM}");

            //// Output:
            //// Sum of 0.1 and 0.2 is 0.300000
            //// Sum of 0.1 and 0.2 is 0.3
            //// Explanation: The double type is save values in binary format 
            #endregion

            #region  q4
            //string str = "Bahaa12345";
            //Console.WriteLine($"Substring of {str} {str.Substring(5,5)}");
            #endregion

            #region  q5
            //int v1 = 10;
            //int v2 = v1;
            //Console.WriteLine(v2);
            //v1 = 150;
            //Console.WriteLine(v2);
            //// Output:v1 is 10 and v2 is 10 after first assignment, then v1 is 150 and v2 is still 10 after changing v1.
            #endregion


            #region  q6
            //int[] arr1 = { 1, 2, 3, 4, 5, 6 };
            //int[] arr2 = arr1;
            //Console.WriteLine(arr2[0]);
            //arr1[0] = 100;
            //Console.WriteLine(arr2[0]);
            //// Output: arr1 and arr2 both reflect the change because they reference the same array in memory.
            #endregion


            #region  q7
            //Console.Write("Enter 1st var : ");
            //string _1st = Console.ReadLine();
            //Console.Write("Enter 2st var : ");
            //string _2st = Console.ReadLine();
            //string _2Input = $"1st var is {_1st} , 2st var is {_2st}";
            //Console.WriteLine(_2Input);
            #endregion

            #region  q9
            //Console.Write("Enter 1st var : ");
            //string _1st = Console.ReadLine();
            //Console.Write("Enter 2st var : ");
            //string _2st = Console.ReadLine();
            //string _2Input = $"1st var is {_1st} , 2st var is {_2st}";
            //Console.WriteLine(_2Input);
            #endregion

            #region  q8
            //Console.Write("Enter principal :");
            //double.TryParse(Console.ReadLine(), out double principal);
            //Console.Write("Enter rate :");
            //double.TryParse(Console.ReadLine(), out double rate);
            //Console.Write("Enter time :  ");
            //double.TryParse(Console.ReadLine(), out double time);
            //double interest = (principal * rate * time) / 100;
            //Console.WriteLine($"The interest = {interest}");
            #endregion


            #region  q9
            //Console.Write("Enter weight  :");
            //double.TryParse(Console.ReadLine(), out double weight);
            //Console.Write("Enter height  :");
            //double.TryParse(Console.ReadLine(), out double height)  ;
            //double BMI = (weight) / (Math.Pow(height ,2));
            //Console.WriteLine($"The BMI  = {BMI}");
            #endregion

            #region  q10
            //Console.Write("Enter temperature :");
            //double.TryParse(Console.ReadLine(), out double temperature);
            //Console.WriteLine(temperature < 10 ? "Just Cold" : temperature > 30 ? "Just Hot" : "Just Good");
            #endregion

            #region  q11
            //// MM-dd-yyyy
            //DateTime.TryParse(Console.ReadLine(), out DateTime  now);
            //now = now == DateTime.MinValue ? DateTime.Now : now;
            //Console.WriteLine($"Today's date : {now.Day} , {now.Month} , {now.Year}");
            //Console.WriteLine($"Today's date : {now.Day} / {now.Month} / {now.Year}");
            //Console.WriteLine($"Today's date : {now.Day} - {now.Month} - {now.Year}");
            #endregion



            #region  q12
            //DateTime date = new DateTime(2024, 6, 14);
            //Console.WriteLine($"The event is on {date:MM/dd/yyyy}");
            //// put : The event is on 06/14/2024
            #endregion


            #region  q13
            //int d;
            //d = Convert.ToInt32(!(30 < 20));
            //Console.WriteLine(d);
            //// answer is: f because (30 < 20) = 0 and !0 = 1 
            //Console.WriteLine(13 / 2 + " " + 13 % 2);
            #endregion

            #region  q14
            ////// answer is: d => 6 1
            #endregion


            #region q15
            //// answer is: d => 6 1
            #endregion

        }
    }
}
