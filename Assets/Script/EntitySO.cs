using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EntityType
{
    player,
    enemy
}

[CreateAssetMenu(fileName = "New Order", menuName = "EntitySO")]
public class EntitySO : ScriptableObject
{
    public EntityType entityType;
    public string entityName;
    public float health;
    public float damage;
}
