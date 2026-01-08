namespace GrafyTAiOMetryka
{
    internal class Program
    {
        static void Main(string[] args)
        {
#if RELEASE
            if (args.Length < 1 || args.Length > 3)
            {
                Usage();
                return;
            }

            int currentIndex = 0;
            bool approximate = false;

            if (args[currentIndex] == "-a")
            {
                approximate = true;
                currentIndex++;
            }

            if (currentIndex >= args.Length)
            {
                Usage();
                return;
            }

            string source = args[currentIndex];
            currentIndex++;

            if (!File.Exists(source))
            {
                Console.WriteLine($"Error: Source file '{source}' does not exist.");
                Usage();
                return;
            }

            string? destination = null;
            if (currentIndex < args.Length)
            {
                destination = args[currentIndex];
                currentIndex++;
            }

            if (currentIndex < args.Length)
            {
                Usage();
                return;
            }

            if (destination != null)
            {
                string? destDir = Path.GetDirectoryName(destination);
                if (!string.IsNullOrEmpty(destDir) && !Directory.Exists(destDir))
                {
                    Console.WriteLine($"Error: Destination directory '{destDir}' does not exist.");
                    return;
                }
            }
#endif
#if DEBUG
            string source = @"C:\Users\kegor\OneDrive\Desktop\Kachanouski_Maksymiuk_Wronkowski\Examples\Odległość\test.txt";
            string? destination = null;
            bool approximate = true;
#endif
            Graph G, H;

            try
            {
                (G, H) = ReadFile(source);
            }
            catch (Exception e)
            {
                Console.WriteLine("Failure while reading source file!");
                Usage();
                return;
            }

            if (H.GetNumberOfVertices() == 0)
            {
                Console.WriteLine("Please provide a non-empty graph H!");
                Usage();
                return;
            }

            ISolver solver = approximate ? new ApproximateSolver() : new ExactSolver();
            string approximatly = approximate ? "approximatly " : string.Empty;
            int edits = solver.Solve(G, H);

            if (destination != null)
            {
                using (StreamWriter sw = new StreamWriter(destination))
                {
                    sw.WriteLine("First graph G:");
                    sw.WriteLine(G.ToString());
                    sw.WriteLine("Seccond graph H:");
                    sw.WriteLine(H.ToString());
                    sw.WriteLine();
                    sw.WriteLine($"Distance between them is {approximatly}{edits} editions");
                }
            }
            else
            {
                Console.WriteLine("First graph G:");
                Console.WriteLine(G.ToString());
                Console.WriteLine("Seccond graph H:");
                Console.WriteLine(H.ToString());
                Console.WriteLine();
                Console.WriteLine($"Distance between them is {approximatly} {edits} editions");
            }
        }

        static void Usage()
        {
            Console.WriteLine("Usage:\n" +
                "program [-a] src [dst]\n" +
                "\n" +
                "-a - calculate approximation\n" +
                "src - source file path containing both graph descriptions and optional number k\n" +
                "dst - optional destination file path to write minimal extension and number of additions\n");
        }

        static (Graph G, Graph H) ReadFile(string path)
        {
            Graph G = new(0), H = new(0);

            if (!File.Exists(path))
                throw new FileNotFoundException();

            using (StreamReader sr = new StreamReader(path))
            {
                G = ReadGraph(sr);

                H = ReadGraph(sr);
            }

            return (G, H);

            static Graph ReadGraph(StreamReader sr)
            {
                string? line = sr.ReadLine();

                Graph G = new Graph(int.Parse(line));

                for (int i = 0; i < G.GetNumberOfVertices(); i++)
                {
                    line = sr.ReadLine();

                    if (line.Trim().Split().Length != G.GetNumberOfVertices())
                        throw new ArgumentException();

                    var nums = line.Trim().Split();

                    for (int j = 0; j < G.GetNumberOfVertices(); j++)
                    {
                        G.AddEdge(i, j, int.Parse(nums[j]));
                    }
                }

                return G;
            }
        }
    }
}
