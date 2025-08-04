namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator33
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
                            input = 'b';
                            state = "1";
                        }
                        else if (input == 'b')
                        {
                            state = "0";
                        }
                        else if (input == 'c')
                        {
                            input = 'a';
                            state = "2";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'b')
                        {
                            state = "0";
                        }
                        else if (input == 'c')
                        {
                            state = "1";
                        }
                        else if (input == 'a')
                        {
                            state = "2";
                            input = 'c';
                        }
                        else return state;
                        break;
                    case "2":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "0";
                        }
                        else if (input == 'c')
                        {
                            state = "1";
                        }
                        else if (input == 'b')
                        {
                            input = 'c';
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
