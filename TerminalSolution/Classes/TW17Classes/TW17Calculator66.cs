namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator66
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
                        }
                        else if(input == 'b')
                        {
                            state = "01";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "22";
                        }
                        else if (input == 'b')
                        {
                            state = "201";
                        }
                        else return state;
                        break;
                    case "2":
                        end -= 1;
                        if (input == 'b')
                        {
                            state = "11";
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