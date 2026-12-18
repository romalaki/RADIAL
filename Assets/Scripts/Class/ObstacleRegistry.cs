using System.Collections.Generic;

public class ObstacleRegistry
{
    private readonly List<Obstacle> _items = new();
    public IReadOnlyList<Obstacle> Items => _items;
    public void Add(Obstacle o) => _items.Add(o);
    public void Remove(Obstacle o) => _items.Remove(o);
}