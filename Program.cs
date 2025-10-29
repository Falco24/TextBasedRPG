using System.Data;

namespace TextBasedRPG
{
    class GameState
    {
        public List<int> stats;
        public int level;

        public GameState(List<int> stats, int level)
        {
            this.stats = stats;
            this.level = level;
        }
    }
    internal class Program
    {
        static string SAVEFILE = "save.txt";
        static StreamReader read = new StreamReader(SAVEFILE);
        static StreamWriter write = new StreamWriter(SAVEFILE);

        static GameState loadGame()
        {
            /* help for future:
            if (paramType == typeof(int))
                args[i] = int.Parse(line);
            else if (paramType == typeof(float))
                args[i] = float.Parse(line);
            else if (paramType == typeof(double))
                args[i] = double.Parse(line);
            else if (paramType == typeof(bool))
                args[i] = bool.Parse(line);
            else if (paramType == typeof(string))
                args[i] = line;
            else if (paramType == typeof(List<int>))
                args[i] = line.Split(',').Select(int.Parse).ToList();
            else if (paramType == typeof(List<string>))
                args[i] = line.Split(',').ToList();
            */
            if (read.Peek() != -1)
            {
                return new GameState(
                    read.ReadLine().Split(',').Select(int.Parse).ToList(),
                    int.Parse(read.ReadLine())
                );
            }
            else
            {
                // default
                return new GameState([1, 4, 6, 3, 2], 1);
            }
        }

        static void saveGame(GameState state)
        {
            // Save stats as comma-separated values
            string statsLine = string.Join(",", state.stats);
            write.WriteLine(statsLine);

            // Save level on a new line
            write.WriteLine(state.level);
        }
        static void Main(string[] args)
        {
            GameState State = loadGame();


            saveGame(State);
        }
    }
}
