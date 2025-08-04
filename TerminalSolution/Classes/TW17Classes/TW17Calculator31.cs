namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator31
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
                            input = 'd';
                            state = "1";
                        }
                        else if (input == 'd')
                        {
                            input = 'a';
                        }
                        else if (input == 'b')
                        {
                            input = 'c';
                            state = "1";
                        }
                        else if (input == 'c')
                        {
                            input = 'd';
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            input = 'b';
                        }
                        else if (input == 'b')
                        {
                            input = 'a';
                            state = "0";
                        }
                        else if (input == 'd')
                        {
                            input = 'c';
                            state = "0";
                        }
                        else if (input == 'c')
                        {
                            input = 'b';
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
