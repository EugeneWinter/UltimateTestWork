namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator8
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
                            input = 'a';
                            state = "1";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "2";
                            input = 'b';
                        }
                        else if (input == 'b')
                        {
                            input = 'a';
                        }
                        else return state;
                        break;
                    case "2":
                        end -= 1;
                        if (input == 'a')
                        {
                            state = "1";
                            input = 'b';
                        }
                        else if (input == 'b')
                        {
                            state = "0";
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
