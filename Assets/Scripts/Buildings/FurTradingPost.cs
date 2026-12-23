using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FurTradingPost : Building
{
    public static int cost = 7;

    public override int returnRevenue(){
        return 3;
    }
    public override double returnFood(){
        return 1;
    }
    public override int returnCulture(){
        return 1;
    }
}
