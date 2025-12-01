namespace AOC2025Day1
{
    internal class Program
    {
        static string PartOne(string data)
        {
            int zeroes = 0;
            int position = 50;
            foreach (string line in data.Split(Environment.NewLine))
            {
                char direction = line[0];
                int distance = Convert.ToInt32(line[1..]);
                switch (direction)
                {
                    case 'L':
                        position -= distance;
                        break;
                    case 'R':
                        position += distance;
                        break;
                }
                position += 100; // -5 % 100 == -5, however we want 95
                position %= 100;
                if (position == 0)
                {
                    zeroes++;
                }
            }
            return Convert.ToString(zeroes);
        }
        static string PartTwo(string data)
        {
            int zeroes = 0;
            int position = 50;
            foreach (string line in data.Split(Environment.NewLine))
            {
                char direction = line[0];
                int distance = Convert.ToInt32(line[1..]);
                zeroes += distance / 100;
                distance %= 100;
                if (direction == 'L')
                {
                    distance *= -1;
                }
                position += distance;
                if (!(direction == 'L' && position - distance == 0) && (position <= 0 || position >= 100))
                {
                    zeroes++;
                }
                position += 100; // -5 % 100 == -5, however we want 95
                position %= 100;
            }
            return Convert.ToString(zeroes);
        }
        static void Main()
        {
            string file = File.ReadAllText(@"../../../input.txt");
            Console.WriteLine(PartOne(file));
            Console.WriteLine(PartTwo(file));
        }
    }
}
