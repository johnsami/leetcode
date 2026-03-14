
namespace NumberofStepstoReduceaNumbertoZero
{
    internal class Program
    {
        public static int NumberOfSteps(int num)
        {
            var stepsCount = 0;
            while (num > 0) { 
                if(num%2 == 0)
                {
                    num /= 2;
                }
                else
                {
                    num -= 1;
                }
                stepsCount++;
            }
            return stepsCount;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
