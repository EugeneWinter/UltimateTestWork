namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator35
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
                            state = "1";
                        }
                        else if (input == 'c')
                        {
                            input = 'b';
                        }
                        else if (input == 'd')
                        {
                            input = 'b';
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'b')
                        {
                            state = "0";
                            input = 'a';
                        }
                        else if (input == 'a')
                        {
                            input = 'd';
                        }
                        else if (input == 'd')
                        {
                            input = 'c';
                            state = "0";
                        }
                        else if (input == 'c')
                        {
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
