using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quizscriptprojectfile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Mathematics Quiz in C# Version");
            int total_score = 0;

            /*The First Problem*/

            Console.WriteLine("1 * 5 + 5 = ?");
            Console.WriteLine("Input the Answer: ");
            int answer_input1 = Convert.ToInt32(Console.ReadLine());
            int answer_result1 = 1 * 5 + 5;
            if (answer_input1 == answer_result1)
            {
                Console.WriteLine("Your Answer is Correct.");
                int score1 = 1;
                total_score = total_score + score1;
            }
            else
            {
                Console.WriteLine("Your Answer is False.");
                int score1 = 0;
                total_score = total_score + score1;
            }

            /*The Second Problem*/

            Console.WriteLine("20 + 6 / 3 = ?");
            Console.WriteLine("Input the Answer: ");
            int answer_input2 = Convert.ToInt32(Console.ReadLine());
            int answer_result2 = 20 + 6 / 3;
            if (answer_input2 == answer_result2)
            {
                Console.WriteLine("Your Answer is Correct.");
                int score2 = 1;
                total_score = total_score + score2;
            }
            else
            {
                Console.WriteLine("Your Answer is False.");
                int score2 = 0;
                total_score = total_score + score2;
            }

            /*The Thirds Problem*/

            Console.WriteLine("12 * 5 / 3 = ?");
            Console.WriteLine("Input the Answer: ");
            int answer_input3 = Convert.ToInt32(Console.ReadLine());
            int answer_result3 = 12 * 5 / 3;
            if (answer_input3 == answer_result3)
            {
                Console.WriteLine("Your Answer is Correct.");
                int score3 = 1;
                total_score = total_score + score3;
            }
            else
            {
                Console.WriteLine("Your Answer is False.");
                int score3 = 0;
                total_score = total_score + score3;
            }

            /*The Fourth Problem*/

            Console.WriteLine("10 * 8 + 2 = ?");
            Console.WriteLine("Input the Answer: ");
            int answer_input4 = Convert.ToInt32(Console.ReadLine());
            int answer_result4 = 10 * 8 + 2;
            if (answer_input4 == answer_result4)
            {
                Console.WriteLine("Your Answer is Correct.");
                int score4 = 1;
                total_score = total_score + score4;
            }
            else
            {
                Console.WriteLine("Your Answer is False.");
                int score4 = 0;
                total_score = total_score + score4;
            }

            /*The Fifth Problem*/

            Console.WriteLine("16 - 6 * 2 = ?");
            Console.WriteLine("Input the Answer: ");
            int answer_input5 = Convert.ToInt32(Console.ReadLine());
            int answer_result5 = 16 - 6 * 2;
            if (answer_input5 == answer_result5)
            {
                Console.WriteLine("Your Answer is Correct.");
                int score5 = 1;
                total_score = total_score + score5;
            }
            else
            {
                Console.WriteLine("Your Answer is False.");
                int score5 = 0;
                total_score = total_score + score5;
            }

            Console.WriteLine("Total Score: "+total_score);
        }
    }

}
