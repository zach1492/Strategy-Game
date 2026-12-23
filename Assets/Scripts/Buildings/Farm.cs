using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Farm : Building
{
    public static int cost = 5;

    public override int returnRevenue(){
        return 0;
    }
    public override double returnFood(int x, int y, Map map){
        double food = 2;
        if(HasActivePolicy("Plantations", map.tiles[x, y].owner)){
            food ++;
        }
        return food;
    }
    public override int returnCulture(){
        return 0;
    }
}
