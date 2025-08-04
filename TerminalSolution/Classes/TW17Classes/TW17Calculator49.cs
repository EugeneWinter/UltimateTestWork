namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator49
    {
        public string Calculate(char input, int end, string state)
        {
            while (end > 0)
            {
                switch (state)
                {
                    case "0":
                        end -= 1;
                        if (input == 'b')
                        {
                            input = 'a';
                            state = "00";
                        }
                        else if (input == 'c')
                        {
                            input = 'a';
                            state = "10";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "11";
                            input = 'b';
                        }
                        else if (input == 'b')
                        {
                            input = 'c';
                        }
                        else if (input == 'c')
                        {
                            state = "0";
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