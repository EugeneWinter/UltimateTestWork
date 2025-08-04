namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator13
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
                        }
                        else if (input == 'b')
                        {
                            input = 'c';
                            state = "1";
                        }
                        else if (input == 'c')
                        {
                            state = "1";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'c')
                        {
                            state = "0";
                            input = 'b';
                        }
                        else if (input == 'b')
                        {
                            input = 'a';
                        }
                        else if (input == 'a')
                        {
                            state = "0";
                            input = 'b';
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
