using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishingBoats : Building
{
    public static int cost = 5;

    public override int returnRevenue(){
        return 1;
    }
    public override double returnFood(){
        return 1.5;
    }
    public override int returnCulture(){
        return 0;
    }
}
