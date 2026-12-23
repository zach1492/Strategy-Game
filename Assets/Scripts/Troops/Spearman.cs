using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spearman : Troops
{
    protected override int cost => 8;

     public Spearman(Player owner) : base(owner)  
    {
        this.name = "Spearman";
        this.attack = 3;
        this.defence = 2;
        this.movement = 2;
        this.range = 1;
        this.health = 12;
        this.maxHealth = health;
        this.isBoat = false;
    }
}
