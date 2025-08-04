namespace TerminalSolution.Classes.TW9Classes
{
    public class TW9Calculator26
    {
        public int Number { get; set; }

        public TW9Calculator26(int number)
        {
            Number = number;
        }

        public bool IsSymmetric()
        {
            string numStr = Number.ToString();
            int length = numStr.Length;
            for (int i = 0; i < length / 2; i++)
            {
                if (numStr[i] != numStr[length - 1 - i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}