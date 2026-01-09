using System;
using DFSSearch;

class Program
{
    class Graph
    {
        private int vertices;
        private int[,] adjMatrix;

        public Graph(int v)
        {
            vertices = v;
            adjMatrix = new int[v, v];
        }

        public void AddEdge(int src, int dest)
        {
            adjMatrix[src, dest] = 1;
            adjMatrix[dest, src] = 1;
        }

        public void RemoveEdge(int src, int dest)
        {
            adjMatrix[src, dest] = 0;
            adjMatrix[dest, src] = 0;
        }

        public void PrintGraph()
        {
            for (int i = 0; i < vertices; i++)
            {
                for (int j = 0; j < vertices; j++)
                {
                    Console.Write(adjMatrix[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
        public int[,] GetAdjMatrix()
        {
            return adjMatrix;
        }

        public int GetVertices()
        {
            return vertices;
        }
    }

    public static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        Graph g = new Graph(4);

        g.AddEdge(0, 1);
        g.AddEdge(0, 2);
        g.AddEdge(1, 2);
        g.AddEdge(2, 3);

        Console.WriteLine("Graph:");
        g.PrintGraph();

        g.RemoveEdge(1, 2);
        Console.WriteLine("\nAfter removing edge between 1 and 2:");
        g.PrintGraph();

        Console.WriteLine("\nDFS traversal starting from vertex 2:");
        DFS.Traverse(g.GetAdjMatrix(), g.GetVertices(), 2);

        Console.WriteLine("\nBFS traversal starting from vertex 2:");
        BFS.Traverse(g.GetAdjMatrix(), g.GetVertices(), 2);
    }
}
