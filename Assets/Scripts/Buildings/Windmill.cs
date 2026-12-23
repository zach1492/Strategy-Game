using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Windmill : Building
{
    public static int cost = 25;

    public override int returnRevenue(int x, int y, Map map)
    {
        int money = 0; 

        foreach (Tile adj in GetAdjacentTiles(x, y, map))
        {
            if (adj != null && adj.building is Farm && adj.owner == map.tiles[x, y].owner)
            {
                money += 2; 
            }
        }

        return money;
    }
}
