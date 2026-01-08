using System;
using System.Collections.Generic;
using System.Text;

namespace GrafyTAiOMetryka
{
    internal class ApproximateSolver : ISolver
    {
        public int Solve(Graph G, Graph H)
        {
            int missingVertices = 0;
            while (Helpers.BinomialCoefficient(G.GetNumberOfVertices() + missingVertices, H.GetNumberOfVertices()) < 1)
            {
                missingVertices++;
            }

            G = new Graph(G, G.GetNumberOfVertices() + missingVertices);

            int operationsCount = missingVertices;

            int[] tG = GetSortedIndices(G);
            int[] tH = GetSortedIndices(H);

            int i = 0;

            int[][] verticeSelections = new int[1][];

            foreach (var P in Permutator.GetCombinations(H.GetNumberOfVertices(), G.GetNumberOfVertices()))
            {
                if (i >= 1)
                    break;

                for (int u = 0; u < H.GetNumberOfVertices(); u++)
                {
                    for (int v = 0; v < H.GetNumberOfVertices(); v++)
                    {
                        int d = H.GetEdge(tH[u], tH[v]) - G.GetEdge(tG[P[u]], tG[P[v]]);
                        if (d > 0)
                        {
                            G.AddEdge(tG[P[u]], tG[P[v]], d);
                            operationsCount += d;
                        }
                    }
                }

                verticeSelections[i] = new int[H.GetNumberOfVertices()];

                for (int t = 0; t < H.GetNumberOfVertices(); t++)
                {
                    verticeSelections[i][tH[t]] = tG[P[t]];
                }

                i++;
            }

            return G.GetNumberOfVertices() + G.GetNumberOfEdges() - H.GetNumberOfEdges() - H.GetNumberOfVertices() + 2 * operationsCount;
        }

        private int[] GetSortedIndices(Graph G)
        {
            int[] tG = new int[G.GetNumberOfVertices()];
            for (int i = 0; i < G.GetNumberOfVertices(); i++)
            {
                tG[i] = i;
            }

            int[] tGSorted = tG.OrderByDescending(ind => G.GetOutgoingEdges(ind)).ToArray();
            return tGSorted;
        }
    }
}
