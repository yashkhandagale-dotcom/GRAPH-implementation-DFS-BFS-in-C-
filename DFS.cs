using System;

namespace DFSSearch
{
    public class DFS
    {
        private static void DFSUTIL(int[,] adjMatrix, int vertices, int currentVertex, bool[] visited)
        {
            visited[currentVertex] = true;
            Console.Write(currentVertex + " ");

            for (int j = 0; j < vertices; j++)
            {
                if (adjMatrix[currentVertex, j] == 1 && !visited[j])
                {
                    DFSUTIL(adjMatrix, vertices, j, visited);
                }
            }
        }
        public static void Traverse(int[,] adjMatrix, int vertices, int startVertex)
        {
            bool[] visited = new bool[vertices];
            DFSUTIL(adjMatrix, vertices, startVertex, visited);
        }
    }
}
