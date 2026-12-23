using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Quarry : Building
{
    public static int cost = 5;

    public override int returnRevenue(){
        return 1;
    }
}
