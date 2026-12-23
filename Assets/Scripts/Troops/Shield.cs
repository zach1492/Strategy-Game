using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shield : Troops
{
    protected override int cost =>8;

    public Shield(Player owner) : base(owner)  
    {
        this.name = "Shield";
        this.attack = 1;
        this.defence = 3;
        this.movement = 2;
        this.range = 1;
        this.health = 15;
        this.maxHealth = this.health;
        this.isBoat = false;
    }
}
