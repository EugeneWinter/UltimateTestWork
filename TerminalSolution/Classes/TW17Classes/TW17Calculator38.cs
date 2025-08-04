using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator38
    {
        public string Calculate(char input, int end, string state)
        {
            while (end > 0)
            {
                switch (state)
                {
                    case "0":
                        end -= 1;
                        if (input == 'a')
                        {
                            input = 'b';
                            state = "1";
                        }
                        else if (input == 'b')
                        {
                            state = "0";
                        }
                        else if (input == 'c')
                        {
                            state = "2";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "1";
                            input = 'c';
                        }
                        else if (input == 'c')
                        {
                            input = 'b';
                            state = "0";
                        }
                        else if (input == 'b')
                        {
                            state = "2";
                        }
                        else return state;
                        break;
                    case "2":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "1";
                            input = 'b';
                        }
                        else if (input == 'b')
                        {
                            state = "0";
                            input = 'a';
                        }
                        else if (input == 'c')
                        {
                            input = 'b';
                            state = "1";
                        }
                        else return state;
                        break;
                    default:
                        return state;
                }

            }
            return state;
        }
    }
}
