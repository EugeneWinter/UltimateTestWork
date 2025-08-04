namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator72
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
                            state = "1";
                        else return state;
                        break;
                    case "00":
                        end -= 1;
                        if (input == 'b')
                        {
                            state = "101";
                            input = 'a';
                        }
                        else return state;
                        break;
                    case "10":
                        end -= 1;
                        if (input == 'a')
                            input = 'b';
                        else return state;
                        break;
                    case "01":
                        end -= 1;
                        if (input == 'b')
                        {
                            input = 'a';
                            state = "010";
                        }
                        else return state;
                        break;
                    case "11":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "01";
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