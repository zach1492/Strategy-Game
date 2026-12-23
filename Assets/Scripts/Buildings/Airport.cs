using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Airport : Building
{
    public static int cost =80;

    public override int returnRevenue(){
        return 5;
    }
}
