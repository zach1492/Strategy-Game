using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Catapult : Troops
{
    protected override int cost => 20;

    public Catapult(Player owner) : base(owner)  
    {
        this.name = "Catapult";
        this.attack = 4;
        this.defence = 1;
        this.movement = 2;
        this.range = 3;
        this.health = 10;
        this.maxHealth = health;

        this.isBoat = false;
    }
}
