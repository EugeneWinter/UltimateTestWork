namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator52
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
                            state = "00";
                            input = 'c';
                        }
                        else if (input == 'c')
                        {
                            state = "001";
                            input = 'a';
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'b')
                        {
                            input = 'a';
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