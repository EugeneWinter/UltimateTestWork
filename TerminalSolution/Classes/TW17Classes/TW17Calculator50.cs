namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator50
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
                            state = "10";
                            input = 'c';
                        }
                        else if (input == 'c')
                        {
                            input = 'a';
                            state = "01";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "010";
                            input = 'c';
                        }
                        else if (input == 'b')
                        {
                            state = "101";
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