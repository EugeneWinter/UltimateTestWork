namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator76
    {
        public string Calculate(char input, int end, string state)
        {
            while (end > 0)
            {
                switch (state)
                {
                    case "00":
                        end -= 1;
                        if (input == 'a')
                            state = "101";
                        else if (input == 'b')
                        {
                            state = "11";
                            input = 'a';
                        }
                        else return state;
                            break;
                    case "10":
                        end -= 1;
                        if (input == 'a')
                            state = "010";
                        if (input == 'b')
                            state = "0";
                        else return state;
                        break;
                    case "11":
                        end -= 1;
                        if (input == 'a')
                            state = "1";
                        else if (input == 'b')
                            state = "00";
                        break;
                    default:
                        return state;
                }
            }
            return state;
        }
    }
}