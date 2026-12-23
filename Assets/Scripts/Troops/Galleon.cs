using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Galleon : Troops
{
    protected override int cost => 40;

    public Galleon(Player owner) : base(owner)  
    {
        this.name = "Galleon";
        this.attack = 20;
        this.defence = 6;
        this.movement = 10;
        this.range = 3;
        this.health = 50;
        this.isBoat = true;
    }
}
