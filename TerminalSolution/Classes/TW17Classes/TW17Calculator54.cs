namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator54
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
                            state = "10";
                        }
                        else if (input == 'c')
                        {
                            state = "11";
                            input = 'b';
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            input = 'c';
                        }
                        else if (input == 'c')
                        {
                            state = "0";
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