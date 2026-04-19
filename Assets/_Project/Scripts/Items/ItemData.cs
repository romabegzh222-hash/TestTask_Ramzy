using UnityEngine;

public enum ItemType { Head, Torso, Weapon, Ammo }

public abstract class ItemData : ScriptableObject
{
    [Header("Общие настройки")]
    public string id;
    public Sprite icon;
    public float weight;
    public int maxStack = 1;
    public ItemType Type; 
}
