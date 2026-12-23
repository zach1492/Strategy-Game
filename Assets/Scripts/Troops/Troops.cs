using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public abstract class Troops 
{
    protected abstract int cost { get; }
    public int attack;
    public int defence;
    public int movement;
    public int range;
    public int health;
    public int maxHealth;

    public Player owner;
    public GameObject troopModel;
    public bool hasMoved;
    public bool hasAttacked;
    public string name;
    public bool isBoat;
    public bool isAir = false;
    public GameObject visual;

    public Troops(Player owner){
        this.owner = owner;
        hasMoved = true;
        hasAttacked = true;
    }
    /*public bool CanMoveTo(Tile tile)
    {
        // --- BOAT RULES ---
        if (isBoat)
        {
            if (tile.tileType != "Ocean" &&
                tile.tileType != "Coast" &&
                tile.tileType != "River")
            {
                return false;
            }
        }
        else
        {
            if (tile.tileType == "Ocean" ||
                tile.tileType == "Coast" ||
                tile.tileType == "River")
            {
                return false;
            }
        }
            bool hasClimbing =
        owner.unlockedTechs.Any(t => t.Name == "Climbing");

    if (tile.tileType == "Mountain" && !hasClimbing)
    {
        return false;
    }
        // no stacking
        if (tile.unit != null)
            return false;

        return true;
    }*/
    
public int Cost
{
    get
    {
        int finalCost = cost;

        if (HasActivePolicy("Conscription", owner))
        {
            finalCost -= 2;
        }
        if (HasActivePolicy("Maritime Industry", owner) && isBoat)
        {
            finalCost -= 5;
        }
        return Mathf.Max(0, finalCost);
    }
}
    protected bool HasActivePolicy(string policyName, Player currentPlayer)
    {
        // Government slots
        foreach (var slot in currentPlayer.currentGovernment.policySlots)
            if (slot.activePolicy != null && slot.activePolicy.name == policyName)
                return true;

        // Ministry slots
        foreach (var ministry in currentPlayer.currentGovernment.ministrysPolicies)
            foreach (var slot in ministry.policySlots)
                if (slot.activePolicy != null && slot.activePolicy.name == policyName)
                    return true;

        // Government building slots
        foreach (var ministry in currentPlayer.currentGovernment.ministrysPolicies)
            foreach (var building in ministry.activeGovernmentBuildings)
                foreach (var slot in building.policySlots)
                    if (slot.activePolicy != null && slot.activePolicy.name == policyName)
                        return true;

        return false;
    }

    public bool CanMoveTo(Tile tile)
    {

        if(!owner.exploredTiles[tile.x, tile.y]&&owner.isPlayer ==true){
            return false;
        }
        if (isAir)
            return true;
        if(tile.forestResource == "Ice")
            return false;
        bool hasSailing = owner.unlockedTechs.Any(t => t.Name == "Sailing");
        bool hasClimbing = owner.unlockedTechs.Any(t => t.Name == "Climbing");

    // --- BOAT RULES ---
    if (isBoat)
    {
        // Boats can ONLY move on water types
        if (tile.tileType != "Ocean" &&
            tile.tileType != "Coast" &&
            tile.tileType != "River")
        {
            if (name != "Boat")
                return false;
        }
    }
    else
    {
        // --- LAND UNIT RULES ---
        // Normally cannot enter water
        if (tile.tileType == "Ocean" ||
            tile.tileType == "Coast" ||
            tile.tileType == "River")
        {
            if (!(tile.hasRoad || tile.hasTrainTrack))
            {
                // or Sailing tech
                if (!hasSailing)
                    return false;
                }
            // BUT allowed if Sailing is unlocked
            //if (!hasSailing)
            //    return false;
        }
    }

    // --- CLIMBING RULES ---
    if (tile.tileType == "Mountain" && !hasClimbing)
        return false;

    // --- NO STACKING ---
    if (tile.unit != null)
        return false;

    return true;
}


}
