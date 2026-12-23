using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Workshop : Building
{
    public static int cost = 5;

    public override int returnRevenue(){
        return 5;
    }
}
