namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator78
    {
        public string Calculate(char input, int end, string state)
        {
            while(end > 0)
            {
                switch (state)
                {
                    case "0":
                        end -= 1;
                        if (input == 'b')
                        {
                            state = "00";
                            input = 'a';
                        }
                        else return state;
                        break;
                    case "00":
                        end -= 1;
                        if (input == 'a')
                            state = "11";
                        else return state;
                        break;
                    case "010":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "101";
                            input = 'b';
                        }
                        else return state;
                        break;
                    case "0110":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "110";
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