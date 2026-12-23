using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoalPowerPlant : Building
{
    public static int cost = 15;

    public override int returnRevenue(){
        return 10;
    }
    public override int returnCulture(){
        return 10;
    }
}
