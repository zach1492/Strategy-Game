using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Palace : Building
{
    public override int  returnRevenue(int x, int y, Map map){
        int money = 1;
        if(HasActivePolicy("Sculptures", map.tiles[x, y].owner)){
            money +=2;
        }
        return money;
    }
    public override double returnFood(){
        return 1;
    }
    public override int returnCulture(int x, int y, Map map){
        int Culture = 1;
        if(HasActivePolicy("Sculptures", map.tiles[x, y].owner)){
            Culture +=2;
        }
        return Culture;
    }
}
