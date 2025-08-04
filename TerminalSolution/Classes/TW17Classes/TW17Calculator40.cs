namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator40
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
                            state = "1";
                            input = 'c';
                        }
                        else if (input == 'c')
                        {
                            state = "11";
                            input = 'b';
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            input = 'b';
                            state = "0";
                        }
                        else if (input == 'b')
                        {
                            input = 'a';
                            state = "101";
                        }
                        else if (input == 'c')
                        {
                            input = 'a';
                            state = "10";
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