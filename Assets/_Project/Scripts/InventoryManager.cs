using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public GameObject slotPrefab;
    public Transform gridParent;
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI weightText;
    public int coins = 525;
    
    private string savePath;
    
    public List<ItemData> allAvailableItems = new List<ItemData>(); 
    
    public List<InventorySlot> allSlots = new List<InventorySlot>();
    public GameObject placeholder;
    public GameObject tooltipPanel;
    public Image tooltipIcon;
    public TextMeshProUGUI tooltipName;
    public TextMeshProUGUI tooltipType;
    public TextMeshProUGUI tooltipWeight;
    public TextMeshProUGUI tooltipStack;

    void Awake()
    {
        Instance = this;
        savePath = System.IO.Path.Combine(Application.persistentDataPath, "save.json");
        
    }

    void Start()
    {
        CreateInventory();
        LoadGame();
        UpdateUI();
    }

    public void CreateInventory()
    {
        foreach (Transform child in gridParent) Destroy(child.gameObject);
        allSlots.Clear();

        for (int i = 0; i < 50; i++)
        {
            GameObject newSlot = Instantiate(slotPrefab, gridParent);
            InventorySlot slotScript = newSlot.GetComponent<InventorySlot>();

            slotScript.slotID = i + 1;

            if (i >= 15)
            {
                slotScript.isLocked = true;

                int generatedPrice = (i - 13) * 5;
                slotScript.price = generatedPrice;

                if (slotScript.priceText != null)
                    slotScript.priceText.text = generatedPrice.ToString();
            }
            else
            {
                slotScript.isLocked = false;
            }

            slotScript.UpdateSlotUI();

            allSlots.Add(slotScript);
        }
    }


    public void AddRandomItem()
    {
        List<ItemData> itemsToChoose = new List<ItemData>();
        foreach (var item in allAvailableItems)
        {
            if (item.id != "PistolAmmo" && item.id != "AssaultRifleAmmo")
            {
                itemsToChoose.Add(item);
            }
        }

        if (itemsToChoose.Count == 0) return;

        ItemData randomItem = itemsToChoose[Random.Range(0, itemsToChoose.Count)];

        for (int i = 0; i < allSlots.Count; i++)
        {
            if (!allSlots[i].isLocked && allSlots[i].currentItem == null)
            {
                allSlots[i].currentItem = randomItem;
                allSlots[i].amount = 1;
                allSlots[i].UpdateSlotUI();

                Debug.Log($"Добавлено [{randomItem.id}] в слот: {i + 1}");

                UpdateUI();
                return;
            }
        }

        Debug.LogError("Инвентарь полон");
    }


    public void UpdateUI()
    {
        if (coinsText != null) coinsText.text = "Монеты: " + coins;

        float totalWeight = 0;
        foreach (var slot in allSlots)
        {
            if (slot.currentItem != null && !slot.isLocked)
                totalWeight += slot.currentItem.weight * slot.amount;
        }
        if (weightText != null) weightText.text = "Вес: " + totalWeight.ToString("F3");
        SaveGame();
    }

    public void AddCoins()
    {
        int randomAmount = Random.Range(9, 100);
        coins += randomAmount;
        Debug.Log($"Добавлено ({randomAmount}) монет");
        UpdateUI();
    }

    public void RemoveRandomItem()
    {
        List<int> occupiedSlots = new List<int>();

        for (int i = 0; i < allSlots.Count; i++)
        {
            if (!allSlots[i].isLocked && allSlots[i].currentItem != null)
            {
                occupiedSlots.Add(i);
            }
        }

        if (occupiedSlots.Count == 0)
        {
            Debug.LogError("Инвентарь пуст");
            return;
        }

        int randomIndex = occupiedSlots[Random.Range(0, occupiedSlots.Count)];
        InventorySlot targetSlot = allSlots[randomIndex];

        string itemName = targetSlot.currentItem.id;
        int amountRemoved = targetSlot.amount;

        targetSlot.currentItem = null;
        targetSlot.amount = 0;
        targetSlot.UpdateSlotUI();

        Debug.Log($"Удалено ({amountRemoved}) [{itemName}] из слота: {randomIndex + 1}");


        UpdateUI();
    }

    public void Shoot()
    {
        List<InventorySlot> weaponsInInventory = new List<InventorySlot>();
        foreach (var slot in allSlots)
        {
            if (!slot.isLocked && slot.currentItem is WeaponData)
            {
                weaponsInInventory.Add(slot);
            }
        }

        if (weaponsInInventory.Count == 0)
        {
            Debug.LogError("Нет оружия");
            return;
        }

        InventorySlot randomWeaponSlot = weaponsInInventory[Random.Range(0, weaponsInInventory.Count)];
        WeaponData weapon = (WeaponData)randomWeaponSlot.currentItem;

        InventorySlot ammoSlot = null;
        foreach (var slot in allSlots)
        {
            if (!slot.isLocked && slot.currentItem != null && slot.currentItem.id == weapon.ammoId)
            {
                ammoSlot = slot;
                break;
            }
        }

        if (ammoSlot == null)
        {
            Debug.LogError($"Нет патронов для {weapon.id}");
            return;
        }

        ammoSlot.amount--;

        if (ammoSlot.amount <= 0)
        {
            ammoSlot.currentItem = null;
        }

        ammoSlot.UpdateSlotUI();
        UpdateUI();
        Debug.Log($"Выстрел из {weapon.id}, патроны: {weapon.ammoId}, урон: {weapon.damage}");
    }

    public void AddAmmo()
    {
        List<ItemData> ammoTypes = new List<ItemData>();
        foreach (var item in allAvailableItems)
        {
            if (item is AmmoData) ammoTypes.Add(item);
        }

        if (ammoTypes.Count == 0) return;
        ItemData selectedAmmo = ammoTypes[Random.Range(0, ammoTypes.Count)];

        int amountToAdd = Random.Range(10, 31);
        int remainingAmmo = amountToAdd;

        foreach (var slot in allSlots)
        {
            if (!slot.isLocked && slot.currentItem == selectedAmmo && slot.amount < selectedAmmo.maxStack)
            {
                int spaceInSlot = selectedAmmo.maxStack - slot.amount;
                int toAdd = Mathf.Min(remainingAmmo, spaceInSlot);

                slot.amount += toAdd;
                remainingAmmo -= toAdd;

                Debug.Log($"Добавлено ({toAdd}) [{selectedAmmo.id}] в существующий слот: {allSlots.IndexOf(slot) + 1}");
                slot.UpdateSlotUI();

                if (remainingAmmo <= 0) break;
            }
        }

        if (remainingAmmo > 0)
        {
            for (int i = 0; i < allSlots.Count; i++)
            {
                if (!allSlots[i].isLocked && allSlots[i].currentItem == null)
                {
                    allSlots[i].currentItem = selectedAmmo;
                    int toAdd = Mathf.Min(remainingAmmo, selectedAmmo.maxStack);
                    allSlots[i].amount = toAdd;
                    remainingAmmo -= toAdd;

                    Debug.Log($"Добавлено ({toAdd}) [{selectedAmmo.id}] в новый слот: {i + 1}");
                    allSlots[i].UpdateSlotUI();

                    if (remainingAmmo <= 0) break;
                }
            }
        }

        if (remainingAmmo > 0)
        {
            Debug.LogError("Инвентарь полон");
        }

        UpdateUI();
    }

    public void SaveGame()
    {
        InventorySaveData data = new InventorySaveData();
        data.coins = coins;
        foreach (var slot in allSlots)
        {
            data.slots.Add(new SlotData
            {
                id = slot.currentItem != null ? slot.currentItem.id : "",
                amount = slot.amount,
                isLocked = slot.isLocked
            });
        }
        System.IO.File.WriteAllText(savePath, JsonUtility.ToJson(data));
    }

    void LoadGame()
    {
        if (!System.IO.File.Exists(savePath)) return;

        InventorySaveData data = JsonUtility.FromJson<InventorySaveData>(System.IO.File.ReadAllText(savePath));
        coins = data.coins;

        for (int i = 0; i < allSlots.Count; i++)
        {
            allSlots[i].isLocked = data.slots[i].isLocked;
            allSlots[i].amount = data.slots[i].amount;

            if (!string.IsNullOrEmpty(data.slots[i].id))
                allSlots[i].currentItem = allAvailableItems.Find(x => x.id == data.slots[i].id);

            allSlots[i].UpdateSlotUI();
        }
    }
    public void UnlockNextAvailableSlot()
    {
        for (int i = 0; i < allSlots.Count; i++)
        {
            if (allSlots[i].isLocked)
            {
                int slotPrice = allSlots[i].price;

                if (coins >= slotPrice)
                {
                    coins -= slotPrice;
                    allSlots[i].isLocked = false;
                    allSlots[i].UpdateSlotUI();

                    UpdateUI();

                    Debug.Log($"Слот куплен за {slotPrice}. Осталось: {coins}");
                    return;
                }
                else
                {
                    Debug.Log("Недостаточно монет для покупки слота!");
                    return;
                }
            }
        }
    }

    public void OpenTooltip(ItemData item)
    {
        if (item == null) return;

        tooltipName.text = "Название: " + item.name;
        tooltipType.text = "Тип: " + item.Type.ToString();
        tooltipWeight.text = "Вес: " + item.weight.ToString("F2") + " кг";
        tooltipStack.text = "Макс. стак: " + item.maxStack.ToString();

        tooltipPanel.SetActive(true);
    }

    public void CloseTooltip()
    {
        tooltipPanel.SetActive(false);
    }








}
