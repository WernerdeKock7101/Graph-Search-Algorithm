using System.Runtime;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace ITDCA_Project_Werner_Q2
{
    internal class Program
    {

        static void Main(string[] args)
        {
           Graph graph = new Graph();

            string grapthLocation = ("graphInfo.txt");
            int linenumber = 0;
            int nodeAmount = 0;
            int edgeAmount = 0;

            foreach (string line in File.ReadAllLines(grapthLocation))
            {
              linenumber++;
               
                if (linenumber == 1) //gets the information from the first line
                {                
                    nodeAmount = Convert.ToInt32(line);
                    for (int i = 0; i < nodeAmount; i++) //Auto generates the nodes based on The Number of Nodes
                    {
                        graph.CreateNode(i + 1);
                    }
                }

                else if (linenumber == 2) //gets the infromation from the secound line
                {
                    edgeAmount = Convert.ToInt32(line);
                }

                else //adds the rest of the lines as edges
                {
                    List<string> list = new List<string>(line.Split(" "));
                    int to = Convert.ToInt32(list[0]);
                    int from = Convert.ToInt32(list[1]);
                    int weight = Convert.ToInt32(list[2]);
                    graph.CreateEdge(to, from, weight);
                }

            }

            graph.Display();

            Console.WriteLine("\nDepth First Search:");
            graph.DFS(1);

            Console.WriteLine("");

            Console.WriteLine("\nBreadth First Search:");
            graph.BFS(1);

            Console.WriteLine("");

        }
        
     


    }

    public class Node
    {
        public int id { get; }
        public Node(int id)
        {
            this.id = id;
        }


    }

    public class Edge
    {

        public int fromNode { get; }
        public int toNode { get; }
        public int edgeWeight { get; }

        public Edge(int fromNode, int toNode, int edgeWeight)
        {
            this.fromNode = fromNode;
            this.toNode = toNode;
            this.edgeWeight = edgeWeight;
        }
    }

    public class Graph
    {
        private List<Node> nodes;
        private List<Edge> edges;
        private Dictionary<int, List<int>> adjList;

        public Graph()
        {
            nodes = new List<Node>();
            edges = new List<Edge>();
            adjList = new Dictionary<int, List<int>>();
        }

        public void CreateNode(int id)
        {
            var newNode = new Node(id);
            nodes.Add(newNode);
            adjList[id] = new List<int>();
        }

        public void CreateEdge(int fromId, int toId, int weight)
        {
            var edge = new Edge(fromId, toId, weight);
            edges.Add(edge);

            adjList[fromId].Add(toId);
            adjList[toId].Add(fromId);

        }

        public void Display()
        {
            Console.WriteLine("Graph Connections:");
            foreach (var edge in edges)
            {
                Console.WriteLine($"FromNode: {edge.fromNode}, ToNode: {edge.toNode}, EdgeWeight: {edge.edgeWeight}");
               
            }
            
        }

        public void DFS(int start)
        {
            bool[] visited = new bool[adjList.Count + 1];
            DFSUtil(start, visited);
        }

        private void DFSUtil(int node, bool[] visited)
        {
            
            visited[node] = true;
            Console.Write(node + " ");

            
            foreach (var neighbor in adjList[node])
            {
                if (!visited[neighbor])
                {
                    DFSUtil(neighbor, visited);
                }
            }
        }


        public void BFS(int start)
        {
            bool[] visited = new bool[adjList.Count + 1];
            var queue = new Queue<int>();

            
            visited[start] = true;
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                
                int node = queue.Dequeue();
                Console.Write(node + " ");

                
                foreach (var neighbor in adjList[node])
                {
                    if (!visited[neighbor])
                    {
                        visited[neighbor] = true;
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }

    }
}
