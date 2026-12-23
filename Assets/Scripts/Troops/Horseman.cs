using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Horseman : Troops
{
    protected override int cost => 8;

    public Horseman(Player owner) : base(owner)  
    {
        this.name = "Horseman";
        this.attack = 2;
        this.defence = 2;
        this.movement = 4;
        this.range = 1;
        this.health = 12;
        this.maxHealth = 12;
        this.isBoat = false;
    }
}
