using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LumberHut : Building
{
    public static int cost = 4;

    public override int returnRevenue(){
        return 1;
    }
    public override int returnCulture(int x, int y, Map map){
        int culture = 1;
        if(HasActivePolicy("Wood Working", map.tiles[x, y].owner)){
            culture =+ 2;
        }
        return culture;

    }
}
