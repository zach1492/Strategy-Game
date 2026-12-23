using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Archer : Troops
{
    protected override int cost => 8;

    public Archer(Player owner) : base(owner)  
    {
        this.name = "Archer";
        this.attack = 2;
        this.defence = 1;
        this.movement = 2;
        this.range = 2;
        this.health = 10;
        this.maxHealth = health;
        this.isBoat = false;
    }
}
