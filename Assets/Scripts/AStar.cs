using System.Collections.Generic;
using System;

public class AStar
{
    private Dictionary<string, List<(string Point, int Time, int Distance)>> _graph;

    public AStar(Dictionary<string, List<(string Point, int Time, int Distance)>> graph)
    {
        _graph = graph;
    }

    public List<string> FindBestRoute(string start, string end)
    {
        if (!_graph.ContainsKey(start) || !_graph.ContainsKey(end))
            return new List<string>();
        var inOpenSet = new HashSet<string>();

        var openSet = new PriorityQueue<Node>();
        var cameFrom = new Dictionary<string, string>();
        var gScore = new Dictionary<string, int>();
        var fScore = new Dictionary<string, int>();

        foreach (var point in _graph.Keys)
        {
            gScore[point] = int.MaxValue;
            fScore[point] = int.MaxValue;
        }

        gScore[start] = 0;
        fScore[start] = HeuristicCostEstimate(start, end);

        openSet.Enqueue(new Node(start, fScore[start]));

        while (openSet.Count > 0)
        {
            var current = openSet.Dequeue();

            if (current.Point == end)
                return ReconstructPath(cameFrom, current.Point);

            foreach (var neighbor in _graph[current.Point])
            {
                int tentativeGScore = gScore[current.Point] + neighbor.Time;

                if (tentativeGScore < gScore[neighbor.Point])
                {
                    cameFrom[neighbor.Point] = current.Point;
                    gScore[neighbor.Point] = tentativeGScore;
                    fScore[neighbor.Point] = gScore[neighbor.Point] + HeuristicCostEstimate(neighbor.Point, end);

                    if (!inOpenSet.Contains(neighbor.Point))
                    {
                        openSet.Enqueue(new Node(neighbor.Point, fScore[neighbor.Point]));
                        inOpenSet.Add(neighbor.Point);
                    }
                }
            }
        }

        return new List<string>();
    }

    private int HeuristicCostEstimate(string a, string b)
    {
        // Если точки совпадают, эвристика равна 0
        if (a == b) return 0;

        // Ищем время перемещения между точками a и b
        if (_graph.TryGetValue(a, out var neighbors))
        {
            foreach (var neighbor in neighbors)
            {
                if (neighbor.Point == b)
                {
                    // Возвращаем время перемещения как эвристику
                    return neighbor.Time;
                }
            }
        }

        // Если связь не найдена, возвращаем минимальное время из всех возможных
        int minTime = int.MaxValue;
        foreach (var neighborList in _graph.Values)
        {
            foreach (var neighbor in neighborList)
            {
                if (neighbor.Time < minTime)
                {
                    minTime = neighbor.Time;
                }
            }
        }

        return minTime == int.MaxValue ? 1 : minTime; // Если граф пуст, возвращаем 1
    }


    private List<string> ReconstructPath(Dictionary<string, string> cameFrom, string current)
    {
        var path = new List<string> { current };
        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            path.Insert(0, current);
        }
        return path;
    }

    private class Node : IComparable<Node>
    {
        public string Point { get; }
        public int EstimatedCost { get; }

        public Node(string point, int estimatedCost)
        {
            Point = point;
            EstimatedCost = estimatedCost;
        }

        public int CompareTo(Node other)
        {
            return EstimatedCost.CompareTo(other.EstimatedCost);
        }
    }
}

// Вспомогательный класс PriorityQueue
public class PriorityQueue<T> where T : IComparable<T>
{
    private List<T> _heap = new List<T>();

    public int Count => _heap.Count;

    public void Enqueue(T item)
    {
        _heap.Add(item);
        int ci = _heap.Count - 1;
        while (ci > 0)
        {
            int pi = (ci - 1) / 2;
            if (_heap[ci].CompareTo(_heap[pi]) >= 0) break;
            Swap(ci, pi);
            ci = pi;
        }
    }

    public T Dequeue()
    {
        T frontItem = _heap[0];
        _heap[0] = _heap[_heap.Count - 1];
        _heap.RemoveAt(_heap.Count - 1);

        int pi = 0;
        while (true)
        {
            int ci = pi * 2 + 1;
            if (ci >= _heap.Count) break;
            int rc = ci + 1;
            if (rc < _heap.Count && _heap[rc].CompareTo(_heap[ci]) < 0)
                ci = rc;
            if (_heap[pi].CompareTo(_heap[ci]) <= 0) break;
            Swap(pi, ci);
            pi = ci;
        }
        return frontItem;
    }

    private void Swap(int i, int j)
    {
        T tmp = _heap[i];
        _heap[i] = _heap[j];
        _heap[j] = tmp;
    }
}