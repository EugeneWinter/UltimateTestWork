namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator59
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
                            state = "12";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "10";
                            input = 'b';
                        }
                        else if (input == 'b')
                        {
                            state = "10";
                            input = 'a';
                        }
                        else return state;
                        break;
                    case "2":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "0";
                            input = 'b';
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