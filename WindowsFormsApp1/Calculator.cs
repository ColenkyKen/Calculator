using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    internal class Calculator
    {

        public static float Calculate(float x, float y, char Sign)
        {
            switch (Sign)
            {
                case '+':
                    return x + y;
                case '-':
                    return x - y;
                case '*':
                    return x * y;
                case '/':
                    return x / y;
                default:
                    throw new ArgumentException();
            }   
        }

        public int Key(char Sym)
        {
            if ("0123456789")
            if ("+-/*".Contains(Sym))
                return 1;
        }

        public static string[] GetExpression(string Text)
        {
            string temp = "";
            string[] result = new string[100];
            int type = 0;
            foreach(char sym in Text)
            {

            }
        }
    }
}
