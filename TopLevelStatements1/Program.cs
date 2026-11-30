namespace TopLevelStatements1
{
    internal class Program
    {
        static void Square(int side, char symbol)
        {
            for(int i = 0; i < side; i++)
            {
                for(int j = 0; j < side; j++)
                {
                    Console.Write(symbol);
                }
                Console.WriteLine();
            }
        }

        static bool IsPoli(int num)
        {
            int tempNum = num;
            int reverse = 0;
            while(tempNum != 0)
            {
                int digit = tempNum % 10;
                reverse = reverse * 10 + digit;
                tempNum /= 10;
            }
            return num == reverse;
        }

        static int[] Filter(int[] origArr, int[] bannedArr) 
        {
            int[] clearArr = new int[origArr.Length];
            int index = 0;
            for(int i = 0; i < origArr.Length; i++)
            {
                bool flag = true;
                for(int j = 0; j < bannedArr.Length; j++)
                {
                    if (origArr[i] == bannedArr[j])
                    {
                        flag = false;
                        break;
                    }
                }
                if(flag == true)
                {
                    clearArr[index] = origArr[i];
                    index++;
                }
            }
            int[] finalArr = new int[index];
            for(int i = 0; i < index; i++)
            {
                finalArr[i] = clearArr[i];
            }
            return finalArr;
        }
        static void Main(string[] args)
        {
            Square(3, '%');
            Console.WriteLine(IsPoli(121));
            int[] arr = new int[5] { 1, 2, 3, 4, 5 };
            int[] banned = new int[3] { 1, 2, 3, };
            int[] final = Filter(arr, banned);
            for(int i = 0;i < final.Length; i++)
            {
                Console.Write($"{final[i]} ");
            }
        }
    }
}
