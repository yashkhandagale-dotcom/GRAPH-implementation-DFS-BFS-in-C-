using System;

namespace DFSSearch
{
    public class BFS
    {
        private static void BFSUTIL(int[,] adjMatrix, int vertices, int startVertex, bool[] visited)
        {
            Queue<int> queue = new Queue<int>();
            visited[startVertex] = true;
            queue.Enqueue(startVertex);

            while (queue.Count > 0)
            {
                int currentVertex = queue.Dequeue();
                Console.Write(currentVertex + " ");

                for (int j = 0; j < vertices; j++)
                {
                    if (adjMatrix[currentVertex, j] == 1 && !visited[j])
                    {
                        visited[j] = true;
                        queue.Enqueue(j);
                    }
                }
            }
        } 
        public static void Traverse(int[,] adjMatrix, int vertices, int startVertex)
        {
            bool[] visited = new bool[vertices];
            BFSUTIL(adjMatrix, vertices, startVertex, visited);
        }
    }
}
