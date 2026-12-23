using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Warehouses : Building
{
    public static int cost = 35;

public override int returnRevenue(int x, int y, Map map)
{
    int money = 0;

    foreach (Tile adj in GetAdjacentTiles(x, y, map))
    {
        if (adj != null &&
            adj.owner == map.tiles[x, y].owner &&
            (
                adj.building != null ||
                (adj.district != null && adj.district.building != null)
            ))
        {
            money += 2;
        }
    }

    return money;
}

}
