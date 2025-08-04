namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator74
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
                            return state;
                        else if (input == 'b')
                        {
                            state = "01";
                            input = 'a';
                        }
                        else return state;
                        break;
                    case "01":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "101";
                            input = 'b';
                        }
                        else if (input == 'b')
                        {
                            state = "110";
                            input = 'a';
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                            state = "010";
                        else if (input == 'b')
                            state = "11";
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