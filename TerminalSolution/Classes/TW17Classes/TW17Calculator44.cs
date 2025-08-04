namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator44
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
                            state = "11";
                        }
                        else if (input == 'b')
                        {
                            state = "11";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            input = 'b';
                            state = "000";
                        }
                        else if (input == 'c')
                        {
                            state = "101";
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