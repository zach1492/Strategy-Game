using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fort : Building
{
    public static int cost = 25;
    
    public override int returnRevenue(){
        return 3;
    }
}
