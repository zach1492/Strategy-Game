using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monument : Building
{
    public static int cost = 8;

    public override int returnCulture(){
        return 3;
    }
}
