using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pasture : Building
{
    public static int cost = 4;

    public override int returnRevenue(){
        return 1;
    }
    public override double returnFood(){
        return 0.5;
    }
}