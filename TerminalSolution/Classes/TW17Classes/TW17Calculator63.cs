namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator63
    {
        public string Calculate(char input, int end, string state)
        {
            while (end > 0)
            {
                switch (state)
                {
                    case "0":
                        end -= 1;
                        if(input == 'a')
                        {
                            state = "010";
                            input = 'b';
                        }
                        else if(input == 'b')
                        {
                            state = "1";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "20";
                        }
                        else if (input == 'b')
                        {
                            state = "2";
                            input = 'a';
                        }
                        else return state;
                        break;
                    case "2":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "01";
                        }
                        else if (input == 'b')
                        {
                            state = "00";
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