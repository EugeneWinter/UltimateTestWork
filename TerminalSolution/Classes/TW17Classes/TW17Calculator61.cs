namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator61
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
                            state = "11";
                            input = 'b';
                        }
                        else if (input == 'b')
                        {
                            state = "2";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'b')
                        {
                            state = "00";
                            input = 'a';
                        }
                        else return state;
                        break;
                    case "2":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "22";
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