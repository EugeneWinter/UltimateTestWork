namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator56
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
                            state = "1";
                        }
                        else if (input == 'b')
                        {
                            state = "01";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'b')
                        {
                            state = "10";
                            input = 'a';
                        }
                        else if (input == 'c')
                        {
                            state = "11";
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