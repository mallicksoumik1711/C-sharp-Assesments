using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NodesParentChild
{
    class Node
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Parent { get; set; } 
        public int Level { get; set; }  
        public int ChildCount { get; set; }

        public Node(string name, int level)
        {
            Id = Guid.NewGuid();
            Name = name;
            Level = level;
            Parent = "-"; 
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //string input = "root -node1 --node2 --node3 ---node4 ----node12 ---node5 ---node6 -node7 --node8 --node9 ---node10 -node11";
            string[] input = {
            "root",
            "-node1",
            "--node2",
            "--node3",
            "---node4",
            "----node12",
            "---node5",
            "---node6",
            "-node7",
            "--node8",
            "--node9",
            "---node10",
            "-node11"
        };

            //string[] items = input.Split(' ');
            string[] items = input;

            List<Node> nodes = new List<Node>();

            foreach (var item in items)
            {
                int level = item.TakeWhile(c => c == '-').Count(); 
                string name = item.Trim('-'); 
                nodes.Add(new Node(name, level));
            }

            for (int i = 0; i < nodes.Count; i++)
            {
                if (nodes[i].Level == 0) continue;

                for (int j = i - 1; j >= 0; j--)
                {
                    if (nodes[j].Level == nodes[i].Level - 1)
                    {
                        nodes[i].Parent = nodes[j].Name;
                        break;
                    }
                }
            }

            foreach (var node in nodes)
            {
                node.ChildCount = nodes.Count(n => n.Parent == node.Name);
            }

            Console.WriteLine("ID | Name | Parent | ChildCount");

            foreach (var node in nodes)
            {
                Console.WriteLine($"{node.Id} | {node.Name} | {node.Parent} | {node.ChildCount}");
            }

            Console.ReadKey();
        }
    }
}
