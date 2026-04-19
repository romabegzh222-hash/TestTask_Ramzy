using System.Collections.Generic;

[System.Serializable]
public class SlotData 
{ 
    public string id; 
    public int amount; 
    public bool isLocked; 
}

[System.Serializable]
public class InventorySaveData { 
    public int coins; 
    public List<SlotData> slots = new List<SlotData>(); 
}
