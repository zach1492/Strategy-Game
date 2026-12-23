using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bank : Building
{
    public static int cost = 30;

    public override int returnRevenue(int x, int y, Map map)
    {
        int money = 0; 

        foreach (Tile adj in GetAdjacentTiles(x, y, map))
        {
            if (adj != null && adj.district != null && adj.owner == map.tiles[x, y].owner)
            {
                money += 1; 
            }
            if (adj != null && adj.district != null && adj.building != null && adj.owner == map.tiles[x, y].owner)
            {
                money += 3; 
            }
        }

        return money;
    }
}
