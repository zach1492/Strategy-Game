using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RammingShip : Troops
{
    protected override int cost =>35;

    public RammingShip(Player owner) : base(owner)  
    {
        this.name = "RammingShip";
        this.attack = 5;
        this.defence = 3;
        this.movement = 5;
        this.range = 1;
        this.health = 30;
        this.maxHealth = health;

        this.isBoat = true;
    }
}
