using System;
using System.Collections.Generic;
using System.Text;

namespace GrafyTAiOMetryka
{
    internal interface ISolver
    {
        public int Solve(Graph G, Graph H);
    }
}
