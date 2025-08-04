namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator42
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
                            input = 'c';
                        }
                        else if (input == 'b')
                        {
                            state = "10";
                            input = 'a';
                        }
                        else if (input == 'c')
                        {
                            state = "01";
                            input = 'b';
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
                            state = "0";
                        }
                        else if (input == 'c')
                        {
                            continue;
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