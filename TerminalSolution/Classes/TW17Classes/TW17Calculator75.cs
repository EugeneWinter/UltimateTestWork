namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator75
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
                            input = 'b';
                        }
                        break;
                    case "00":
                        end -= 1;
                        if (input == 'b')
                            state = "100";
                        else return state;
                        break;
                    case "01":
                        end -= 1;
                        if (input == 'b')
                        {
                            state = "101";
                            input = 'a';
                        }
                        break;
                    case "10":
                        end -= 1;
                        if (input == 'b')
                        {
                            state = "001";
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