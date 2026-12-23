using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Warrior : Troops
{
    protected override int cost => 5;

    public Warrior(Player owner) : base(owner)  // Call base constructor
    {
        this.name = "Warrior";
        this.attack = 2;
        this.defence = 2;
        this.movement = 2;
        this.range = 1;
        this.health = 12;
        this.maxHealth = 12;
        this.isBoat = false;
    }

}
