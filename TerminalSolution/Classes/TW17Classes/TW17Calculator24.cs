using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator24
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
                            input = 'c';
                        }
                        else if (input == 'c')
                        {
                            input = 'a';
                            state = "1";
                        }
                        else if (input == 'b')
                        {
                            input = 'a';
                            state = "1";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "0";
                        }
                        else if (input == 'c')
                        {
                            input = 'b';
                        }
                        else if (input == 'b')
                        {
                            input = 'a';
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
