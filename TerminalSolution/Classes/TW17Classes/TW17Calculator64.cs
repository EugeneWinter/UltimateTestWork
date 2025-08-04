namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator64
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
                            state = "1";
                            input = 'b';
                        }
                        else if(input == 'b')
                        {
                            state = "01";
                            input = 'a';
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "2";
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