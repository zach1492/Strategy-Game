using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mine : Building
{
    public static int cost = 7;

    public override int returnRevenue(int x, int y, Map map){
        int money = 4;
        if(HasActivePolicy("Mining Rights", map.tiles[x, y].owner)){
            money +=2;
        }
        return money;
    }
    public override double returnFood(){
        return 0;
    }
    public override int returnCulture(){
        return 0;
    }
}
