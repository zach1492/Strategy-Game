using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Knight : Troops
{
    protected override int cost => 25;

    public Knight(Player owner) : base(owner)  
    {
        this.name = "Knight";
        this.attack = 4;
        this.defence = 4;
        this.movement = 6;
        this.range = 1;
        this.health = 20;
        this.maxHealth = health;

        this.isBoat = false;
    }
}
