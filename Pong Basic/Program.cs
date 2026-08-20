namespace Pong_Basic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int fieldLength = 50, fieldWidth = 15;
            const char fieldTile = '#';
            string line = string.Concat(Enumerable.Repeat(fieldTile, fieldLength));

            while (true)
            {
                Console.Clear();
                for (int i = 0; i < fieldWidth; i++)
                {
                    Console.WriteLine(line);
                }
            }
        }
    }
}
