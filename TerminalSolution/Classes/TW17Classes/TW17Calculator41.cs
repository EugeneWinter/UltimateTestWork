namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator41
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
                            input = 'c';
                        }
                        else if (input == 'b')
                        {
                            state = "01";
                            input = 'c';
                        }
                        else if (input == 'c')
                        {
                            input = 'b';
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            input = 'b';
                            state = "10";
                        }
                        else if (input == 'b')
                        {
                            state = "00";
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