using System;
using System.Collections.Generic;
using System.Text;

namespace GrafyTAiOMetryka
{
    internal class ExactSolver : ISolver
    {
        public int Solve(Graph G, Graph H)
        {
            int missingVertices = 0;
            while (Helpers.BinomialCoefficient(G.GetNumberOfVertices() + missingVertices, H.GetNumberOfVertices()) < 1)
            {
                missingVertices++;
            }

            G = new Graph(G, G.GetNumberOfVertices() + missingVertices);

            int minimalEdgeAdditions = int.MaxValue;
            Graph minimalExtension = new Graph(0);

            int[][] subsets = Permutator.GetCombinations(H.GetNumberOfVertices(), G.GetNumberOfVertices()).ToArray();
            int[][] permutations = Permutator.GetPermutations(H.GetNumberOfVertices()).ToArray();

            int[][] verticeSelections = new int[1][];

            foreach (var selection in Permutator.GetCombinations(1, subsets.Length))
            {
                foreach (int[] permutationSelection in Permutator.GetWords(1, permutations.Length))
                {
                    Graph copy = new Graph(G);
                    int currentEdgeAdditions = 0;

                    for (int i = 0; i < 1; i++)
                    {
                        for (int u = 0; u < H.GetNumberOfVertices(); u++)
                        {
                            int gu = subsets[selection[i]][permutations[permutationSelection[i]][u]];
                            for (int v = 0; v < H.GetNumberOfVertices(); v++)
                            {
                                int gv = subsets[selection[i]][permutations[permutationSelection[i]][v]];

                                int d = H.GetEdge(u, v) - copy.GetEdge(gu, gv);

                                if (d > 0)
                                {
                                    copy.AddEdge(gu, gv, d);
                                    currentEdgeAdditions += d;

                                    if (currentEdgeAdditions >= minimalEdgeAdditions)
                                        goto skip;
                                }
                            }
                        }

                        verticeSelections[i] = new int[H.GetNumberOfVertices()];

                        for (int t = 0; t < H.GetNumberOfVertices(); t++)
                        {
                            verticeSelections[i][t] = subsets[selection[i]][permutations[permutationSelection[i]][t]];
                        }
                    }

                    if (currentEdgeAdditions < minimalEdgeAdditions)
                    {
                        minimalEdgeAdditions = currentEdgeAdditions;
                        minimalExtension = copy;
                    }

                skip:;
                }
            }

            return G.GetNumberOfVertices() + G.GetNumberOfEdges() - H.GetNumberOfVertices() - H.GetNumberOfEdges() + 2 * (missingVertices + minimalEdgeAdditions);
        }
    }
}
