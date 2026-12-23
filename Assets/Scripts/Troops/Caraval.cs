using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Caraval : Troops
{
    protected override int cost => 75;

    public Caraval(Player owner) : base(owner)  
    {
        this.name = "Caraval";
        this.attack = 7;
        this.defence = 5;
        this.movement = 6;
        this.range = 2;
        this.health = 30;
        this.maxHealth = health;

        this.isBoat = true;
    }
}
