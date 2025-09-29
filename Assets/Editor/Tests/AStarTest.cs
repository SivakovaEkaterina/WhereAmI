using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class AStarTest
{
    private Dictionary<string, List<(string Point, int Time, int Distance)>> _testGraph;

    [SetUp]
    public void Setup()
    {
        _testGraph = new Dictionary<string, List<(string, int, int)>>
        {
            ["A"] = new List<(string, int, int)> { ("B", 10, 10), ("C", 20, 20) },
            ["B"] = new List<(string, int, int)> { ("D", 15, 15) },
            ["C"] = new List<(string, int, int)> { ("D", 5, 5) },
            ["D"] = new List<(string, int, int)> { ("E", 10, 10) },
            ["E"] = new List<(string, int, int)>()
        };
    }

    [Test]
    public void FindBestRoute_ReturnsCorrectPath_ForSimpleGraph()
    {
        var aStar = new AStar(_testGraph);
        var expectedPath = new List<string> { "A", "B", "D", "E" };
        var result = aStar.FindBestRoute("A", "E");
        Assert.AreEqual(expectedPath, result);
    }

    [Test]
    public void FindBestRoute_ReturnsEmptyList_WhenNoPathExists()
    {
        var aStar = new AStar(_testGraph);
        var result = aStar.FindBestRoute("E", "A");
        Assert.IsEmpty(result);
    }

    [Test]
    public void FindBestRoute_ReturnsSinglePoint_WhenStartEqualsEnd()
    {
        var aStar = new AStar(_testGraph);
        var result = aStar.FindBestRoute("C", "C");
        Assert.AreEqual(new List<string> { "C" }, result);
    }

    [Test]
    public void FindBestRoute_ChoosesOptimalPath_BasedOnTimeCost()
    {
        var aStar = new AStar(_testGraph);
        var expectedPath = new List<string> { "A", "B", "D", "E" };
        var result = aStar.FindBestRoute("A", "E");
        Assert.AreEqual(expectedPath, result);
    }

    [Test]
    public void FindBestRoute_WorksWithDisconnectedNodes()
    {
        _testGraph["F"] = new List<(string, int, int)>();
        var aStar = new AStar(_testGraph);
        var result1 = aStar.FindBestRoute("A", "F");
        var result2 = aStar.FindBestRoute("F", "F");
        Assert.IsEmpty(result1);
        Assert.AreEqual(new List<string> { "F" }, result2);
    }

    [Test]
    public void HeuristicCostEstimate_ReturnsZero_ForSamePoints()
    {
        var aStar = new AStar(_testGraph);
        int cost = aStar.GetType()
            .GetMethod("HeuristicCostEstimate", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .Invoke(aStar, new object[] { "A", "A" }) as int? ?? -1;
        Assert.AreEqual(0, cost);
    }

    [Test]
    public void HeuristicCostEstimate_ReturnsDirectEdgeCost_WhenDirectConnectionExists()
    {
        var aStar = new AStar(_testGraph);
        int cost = aStar.GetType()
            .GetMethod("HeuristicCostEstimate", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .Invoke(aStar, new object[] { "A", "B" }) as int? ?? -1;
        Assert.AreEqual(10, cost);
    }
}

