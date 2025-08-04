namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator62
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
                            state = "10";
                            input = 'b';
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "20";
                            input = 'b';
                        }
                        else if (input == 'b')
                        {
                            state = "11";
                        }
                        else return state;
                        break;
                    case "2":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "00";
                            input = 'b';
                        }
                        else if (input == 'b')
                        {
                            state = "22";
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