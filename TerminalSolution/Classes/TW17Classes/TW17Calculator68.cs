namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator68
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
                            state = "2";
                        }
                        else if(input == 'b')
                        {
                            state = "110";
                            input = 'c';
                        }
                        else if (input == 'c')
                        {
                            state = "2";
                            input = 'b';
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if(input == 'b')
                        {
                            input = 'a';
                            state = "2";
                        }
                        else return state;
                        break;
                    case "2":
                        end -= 1;
                        if(input == 'a')
                        {
                            input = 'b';
                            state = "101";
                        }
                        else if (input == 'c')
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