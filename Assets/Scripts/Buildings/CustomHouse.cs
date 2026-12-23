using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomHouse : Building
{
    public static int cost = 18;

    public override int returnRevenue(int x, int y, Map map){
        Tile tile = map.tiles[x, y];

        if (tile.district != null)
        {
            return tile.district.returnLevel(x, y, map);
        }

        return 0; 
    }
}
