namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator48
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
                            state = "01";
                            input = 'c';
                        }
                        else if (input == 'c')
                        {
                            state = "10";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "10";
                        }
                        else if (input == 'c')
                        {
                            state = "01";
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