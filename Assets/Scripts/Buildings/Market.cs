using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Market : Building
{
    public static int cost = 12;
    public override int returnRevenue(int x, int y, Map map)
    {
        int money = 0; 

        foreach (Tile adj in GetAdjacentTiles(x, y, map))
        {
            if (adj != null  && adj.owner == map.tiles[x, y].owner && adj.building != null)
            {
                money += 1; 
            }
        }

        return money;
    }
    public void createTradeRoute(){
        //nigga
    }
}
