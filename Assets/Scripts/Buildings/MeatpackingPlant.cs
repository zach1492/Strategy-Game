using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeatpackingPlant : Building
{
    public static int cost = 10;

    public override double returnFood(int x, int y, Map map)
    {
        double food = 0; 

        foreach (Tile adj in GetAdjacentTiles(x, y, map))
        {
            if (adj != null && adj.building is Pasture && adj.owner == map.tiles[x, y].owner)
            {
                food += 2; 
            }
        }

        return food;
    }

    public override int returnRevenue(int x, int y, Map map)
    {
        int money = 0; 

        foreach (Tile adj in GetAdjacentTiles(x, y, map))
        {
            if (adj != null && adj.building is Mine && adj.owner == map.tiles[x, y].owner)
            {
                money += 2; 
            }
        }

        return money;
    }
}
