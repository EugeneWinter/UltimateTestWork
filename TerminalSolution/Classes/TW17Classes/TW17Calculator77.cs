namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator77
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
                            state = "11";
                        else if (input == 'b')
                        {
                            state = "10";
                            input = 'a';
                        }
                        else return state;
                        break;
                    case "10":
                        end -= 1;
                        if (input == 'a')
                            return state;
                        else return state;
                    case "110":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "01";
                            input = 'b';
                        }
                        else return state;
                        break;
                    case "111":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "00";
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