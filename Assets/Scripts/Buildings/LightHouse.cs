using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightHouse : Building
{
    public static int cost = 15;

    public override int returnRevenue(){
        return 3;
    }
    public override double returnFood(){
        return 3;
    }
    public override int returnCulture(){
        return 3;
    }
}
