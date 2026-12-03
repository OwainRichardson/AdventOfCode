using AdventOfCode._2026.Models;
using AdventOfCode.Common;

namespace AdventOfCode._2026;

public class D_03_2 : IDay
{
    public int Day => 3;
    public int Year => 2026;
    public int Part => 2;

    public string Execute()
    {
        string[] inputs = File.ReadAllLines(@"2026\Data\day03.txt");

        List<Tree> trees = ParseInputs(inputs);

        int maxY = inputs.Count() - 1;
        int maxX = inputs[0].Length - 1;

        int treeCount = 0;

        foreach (Tree tree in trees)
        {
            int distanceToEdge = maxX - tree.X;
            int distanceToBottom = maxY - tree.Y;

            int maxDistanceToCheck = Math.Max(distanceToEdge, distanceToBottom);

            for (int d = 1; d <= maxDistanceToCheck; d++)
            {
                if (FindSquare(tree, trees, d))
                {
                    treeCount++;
                }
            }

            int rotatedTrees = FindRotatedSquare(tree, trees);
            treeCount += rotatedTrees;
        }

        return treeCount.ToString();
    }

    private int FindRotatedSquare(Tree tTree, List<Tree> trees)
    {
        List<Tree> rightHandTrees = trees.Where(t => t.Y > tTree.Y && t.X > tTree.X).ToList();
        int treeCount = 0;

        foreach (Tree rhTree in rightHandTrees)
        {
            int xDistance = rhTree.X - tTree.X;
            int yDistance = rhTree.Y - tTree.Y;
         
            Tree lhTree = trees.FirstOrDefault(t => t.X == (tTree.X - yDistance) && t.Y == (tTree.Y + xDistance));
            Tree bTree = trees.FirstOrDefault(t => t.X == (rhTree.X - yDistance) && t.Y == (rhTree.Y + xDistance));

            if (lhTree != null && bTree != null)
            {
                treeCount++;
            }
        }

        return treeCount;
    }

    private bool FindSquare(Tree tree, List<Tree> trees, int distanceToCheck)
    {
        Tree rightTree = trees.FirstOrDefault(t => t.X == tree.X + distanceToCheck && t.Y == tree.Y);
        Tree downTree = trees.FirstOrDefault(t => t.X == tree.X && t.Y == tree.Y + distanceToCheck);
        Tree downRightTree = trees.FirstOrDefault(t => t.X == tree.X + distanceToCheck && t.Y == tree.Y + distanceToCheck);

        if (rightTree != null && downTree != null && downRightTree != null)
        {
            return true;
        }

        return false;
    }

    private List<Tree> ParseInputs(string[] inputs)
    {
        List<Tree> trees = new();

        for (int y = 0; y < inputs.Length; y++)
        {
            for (int x = 0; x < inputs[y].Length; x++)
            {
                if (inputs[y][x] == '#')
                {
                    trees.Add(new(x, y));
                }
            }
        }

        return trees;
    }
}
