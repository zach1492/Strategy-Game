using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Frigate : Troops
{
    protected override int cost => 120;

    public Frigate(Player owner) : base(owner)  
    {
        this.name = "Frigate";
        this.attack = 8;
        this.defence = 6;
        this.movement = 8;
        this.range = 2;
        this.health = 35;
        this.maxHealth = health;

        this.isBoat = true;
    }
}
