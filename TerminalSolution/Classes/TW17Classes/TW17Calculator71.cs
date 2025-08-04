namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator71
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
                            input = 'c';
                            state = "21";
                        }
                        else if (input == 'c')
                            state = "11";
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            input = 'b';
                            state = "02";
                        }
                        else if (input == 'b')
                        {
                            state = "11";
                            input = 'a';
                        }
                        else if (input == 'c')
                            state = "22";
                        else return state;
                        break;
                    case "2":
                        end -= 1;
                        if (input == 'b')
                        {
                            input = 'c';
                        }
                        else if (input == 'c')
                            state = "00";
                        else return state;
                            break;
                    case "01":
                        end -= 1;
                        if (input == 'b')
                        {
                            input = 'a';
                            state = "010";
                        }
                        else return state;
                        break;
                    case "11":
                        end -= 1;
                        if (input == 'b')
                        {
                            input = 'a';
                            state = "1";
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