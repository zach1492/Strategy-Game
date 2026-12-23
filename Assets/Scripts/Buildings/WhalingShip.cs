using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhalingShip : Building
{
    public static int cost = 25;

    public override int returnRevenue(){
        return 5;
    }
}
