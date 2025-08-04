namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator67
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
                            state = "21";
                            input = 'a';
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
                            state = "2";
                        }
                        else if (input == 'b')
                        {
                            state = "2";
                        }
                        else return state;
                        break;
                    case "2":
                        end -= 1;
                        if (input == 'b')
                        {
                            state = "00";
                            input = 'c';
                        }
                        else if (input == 'c')
                        {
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