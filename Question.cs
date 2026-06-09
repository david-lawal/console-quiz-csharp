using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleQuiz1
{
    public class Question
    {
        public int Number1 { get; private set; }
        public int Number2 { get; private set; }
        public string Operator { get; private set; }
        public int CorrectAnswer { get; private set; }

        public Question(int number1, int number2, string op)
        {
            Number1 = number1;
            Number2 = number2;
            Operator = op;

            CorrectAnswer = CalculateAnswer();
        }

        private int CalculateAnswer()
        {
            switch (Operator)
            {
                case "+":
                    return Number1 + Number2;

                case "-":
                    return Number1 - Number2;

                case "*":
                    return Number1 * Number2;

                case "/":
                    return Number1 / Number2;

                default:
                    return 0;
            }
        }

        public override string ToString()
        {
            return Number1 + " " + Operator + " " + Number2;
        }
    }
}
