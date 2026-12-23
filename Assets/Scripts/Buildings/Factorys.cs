using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Factorys : Building
{
    public static int cost = 50;

    public override int returnRevenue(int x, int y, Map map)
    {
        int money = 0; 

        foreach (Tile adj in GetAdjacentTiles(x, y, map))
        {
            if (adj != null && (adj.building is Mine||adj.building is Quarry)&& adj.owner == map.tiles[x, y].owner)
            {
                money += 4; 
            }
        }

        return money;
    }
}
