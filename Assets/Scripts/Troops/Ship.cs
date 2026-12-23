using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ship : Troops
{
    protected override int cost => 30;

    public Ship(Player owner) : base(owner)  
    {
        this.name = "Ship";
        this.attack = 4;
        this.defence = 3;
        this.movement = 5;
        this.range = 2;
        this.health = 20;
        this.maxHealth = health;

        this.isBoat = true;
    }
}
