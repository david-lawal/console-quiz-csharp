using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleQuiz1
{
    public class QuizGame
    {
        private Random random = new Random();
        private string[] operators = { "+", "-", "*", "/" };

        public void Start()
        {
            Console.WriteLine("Welcome to Mixed Maths Quiz");

            bool playAgain;

            do
            {
                int maxValue = ChooseDifficulty();
                Play(maxValue);

                Console.Write("\nWould you like to play again (y/n): ");
                string playAgainInput = Console.ReadLine();

                playAgain = playAgainInput != null && playAgainInput.ToLower() == "y";

                Console.Clear();

            } while (playAgain);

            Console.WriteLine("Thanks for playing! Goodbye!");
            Thread.Sleep(1000);
        }

        private void Play(int maxValue)
        {
            int score = 0;
            int totalQuestions = 10;
            List<string> history = new List<string>();

            for (int i = 1; i <= totalQuestions; i++)
            {
                Question question = GenerateQuestion(maxValue);

                Console.WriteLine();
                Console.WriteLine("Question " + i + ": What is " + question + "? (You have 10 seconds)");

                string input = WaitForInput(10);

                if (input == null)
                {
                    Console.WriteLine("Time's up!");
                    history.Add("Question " + i + ": " + question + " = Timed Out (Ans: " + question.CorrectAnswer + ")");
                    continue;
                }

                int userAnswer;

                if (int.TryParse(input, out userAnswer))
                {
                    if (userAnswer == question.CorrectAnswer)
                    {
                        Console.WriteLine("Correct!");
                        score++;
                        history.Add("Question " + i + ": " + question + " = " + userAnswer + " (Correct)");
                    }
                    else
                    {
                        Console.WriteLine("Incorrect!");
                        history.Add("Question " + i + ": " + question + " = " + userAnswer + " (Ans: " + question.CorrectAnswer + ")");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Skipping question.");
                    history.Add("Question " + i + ": " + question + " = Invalid (Ans: " + question.CorrectAnswer + ")");
                }
            }

            ShowResults(score, totalQuestions, history);
        }

        private Question GenerateQuestion(int maxValue)
        {
            string op = operators[random.Next(operators.Length)];
            int a;
            int b;

            if (op == "/")
            {
                b = random.Next(1, Math.Min(maxValue, 12));
                int result = random.Next(1, maxValue / b + 1);
                a = b * result;
            }
            else
            {
                a = random.Next(1, maxValue + 1);
                b = random.Next(1, maxValue + 1);
            }

            return new Question(a, b, op);
        }

        private int ChooseDifficulty()
        {
            Console.WriteLine();
            Console.WriteLine("Select difficulty level:");
            Console.WriteLine("1. Easy (1-10)");
            Console.WriteLine("2. Medium (1-20)");
            Console.WriteLine("3. Hard (1-50)");
            Console.Write("Your choice (1-3): ");

            while (true)
            {
                string input = Console.ReadLine();

                if (input == "1")
                {
                    return 10;
                }

                if (input == "2")
                {
                    return 20;
                }

                if (input == "3")
                {
                    return 50;
                }

                Console.WriteLine("Invalid input. Please enter 1, 2 or 3.");
            }
        }

        private string WaitForInput(int seconds)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            while (stopwatch.Elapsed.TotalSeconds < seconds)
            {
                if (Console.KeyAvailable)
                {
                    return Console.ReadLine();
                }
            }

            return null;
        }

        private void ShowResults(int score, int totalQuestions, List<string> history)
        {
            Console.WriteLine();
            Console.WriteLine("Quiz Complete! Here's your performance:");

            foreach (string record in history)
            {
                Console.WriteLine(record);
            }

            Console.WriteLine("Final Score: " + score + "/" + totalQuestions);
        }
    }
}
