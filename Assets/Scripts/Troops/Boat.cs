using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boat : Troops
{
    public Troops unitToCarry;
    protected override int cost => 0;
    
    public Boat(Player owner,Troops unitToCarry) : base(owner)  
    {
        this.name = "Boat";
        this.attack = 2;
        this.defence = 3;
        this.movement = 6;
        this.range = 1;
        this.health = 12;
        this.isBoat = true;
                this.maxHealth = health;

        this.unitToCarry=unitToCarry;
    }
}
