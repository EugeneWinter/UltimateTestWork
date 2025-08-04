namespace TerminalSolution.Classes.TW17Classes
{
    public class TW17Calculator3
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
                            input = 'b';
                            state = "1";
                        }
                        if (input == 'b')
                        {
                            input = 'c';
                        }
                        else if (input == 'c')
                        {
                            input = 'a';
                            state = "1";
                        }
                        else return state;
                        break;
                    case "1":
                        end -= 1;
                        if(input == 'a')
                        {
                            input = 'b';
                            state = "0";
                        }
                        else if (input == 'b')
                        {
                            state = "0";
                            input = 'c';
                        }
                        else if (input == 'c')
                        {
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
