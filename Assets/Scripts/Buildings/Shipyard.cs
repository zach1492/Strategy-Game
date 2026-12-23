using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shipyard : Building
{
    public static int cost = 20;

    public override int returnRevenue(){
        return 6;
    }
}
