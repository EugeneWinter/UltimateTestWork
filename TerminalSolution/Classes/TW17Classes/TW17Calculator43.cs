namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator43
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
                            state = "00";
                            input = 'b';
                        }
                        else if (input == 'c')
                        {
                            state = "10";
                            input = 'a';
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            input = 'b';
                            state = "0";
                        }
                        else if (input == 'b')
                        {
                            state = "11";
                            input = 'c';
                        }
                        else if (input == 'c')
                        {
                            state = "01";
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