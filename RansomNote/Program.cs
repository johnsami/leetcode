namespace RansomNote
{
    internal class Program
    {
        public static bool CanConstruct(string ransomNote, string magazine)
        {

            var magazineList= magazine.ToList();
            foreach (var c in ransomNote) { 
                if(magazineList.Contains(c))
                {
                    magazineList.Remove(c);
                }
                else
                {
                    return false;
                }
            }
            return true;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
