using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Swordsman : Troops
{
    protected override int cost => 15;

    public Swordsman(Player owner) : base(owner)  
    {
        this.name = "Swordsman";
        this.attack = 3;
        this.defence = 3;
        this.movement = 2;
        this.range = 1;
        this.health = 15;
        this.maxHealth = health;

        this.isBoat = false;
    }
}
