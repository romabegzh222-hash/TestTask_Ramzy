using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    public Image iconImage;
    public TextMeshProUGUI amountText;
    public GameObject lockVisual;
    public TextMeshProUGUI priceText;
    public ItemData currentItem;
    public int amount;
    public bool isLocked;
    public int price;
    private CanvasGroup canvasGroup;
    private Vector3 startPosition;
    private Transform originalParent;
    private int originalIndex;
    public int slotID;


    public void UpdateSlotUI()
    {
        if (lockVisual != null) lockVisual.SetActive(isLocked);
        if (priceText != null) priceText.gameObject.SetActive(isLocked);

        if (isLocked)
        {
            iconImage.gameObject.SetActive(false);
            amountText.gameObject.SetActive(false);
        }
        else
        {
            bool hasItem = currentItem != null;

            iconImage.gameObject.SetActive(hasItem);

            if (hasItem)
            {
                iconImage.sprite = currentItem.icon;

                if (amount > 1)
                {
                    amountText.gameObject.SetActive(true);
                    amountText.text = amount.ToString();
                }
                else
                {
                    amountText.gameObject.SetActive(false);
                }
            }
            else
            {
                amountText.gameObject.SetActive(false);
            }
        }
    }



    private void Awake()
    {
        Button btn = GetComponent<Button>();
        if (btn == null) btn = gameObject.AddComponent<Button>();
        
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(OnSlotClicked);
    }

    private void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }


    private void OnSlotClicked()
    {
        if (isLocked)
        {
            InventoryManager.Instance.UnlockNextAvailableSlot();
        }
        else if (currentItem != null)
        {
            InventoryManager.Instance.OpenTooltip(currentItem);
        }
    }


    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isLocked || currentItem == null) return;

        originalIndex = transform.GetSiblingIndex();

        startPosition = transform.position;
        originalParent = transform.parent;

        GameObject ph = InventoryManager.Instance.placeholder;
        ph.transform.SetParent(originalParent);
        ph.transform.SetSiblingIndex(originalIndex);
        ph.SetActive(true);

        transform.SetParent(transform.root);
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }



    public void OnDrag(PointerEventData eventData)
    {
        if (isLocked || currentItem == null) return;
        transform.position = eventData.position;
    }



    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        InventoryManager.Instance.placeholder.SetActive(false);

        transform.SetParent(originalParent);
        transform.SetSiblingIndex(originalIndex);
        transform.localPosition = Vector3.zero;
    }



    public void OnDrop(PointerEventData eventData)
    {
        InventorySlot draggedSlot = eventData.pointerDrag.GetComponent<InventorySlot>();
        if (draggedSlot != null && !isLocked)
        {
            SwapOrStack(draggedSlot);
        }
    }


    void SwapOrStack(InventorySlot source)
    {
        if (source == this) return;

        int fromIdx = source.slotID;
        int toIdx = this.slotID;

        string draggedName = (source.currentItem != null) ? source.currentItem.name : "Пусто";
        string targetName = (this.currentItem != null) ? this.currentItem.name : "Пусто";

        if (currentItem != null && currentItem == source.currentItem && currentItem.maxStack > 1)
        {
            int total = amount + source.amount;

            if (total <= currentItem.maxStack)
            {
                amount = total;
                source.currentItem = null;
                source.amount = 0;
                Debug.Log($"Предмет [{draggedName}] полностью перемещен из слота {fromIdx} в слот {toIdx} (стакнут)");
            }
            else
            {
                int remainder = total - currentItem.maxStack;
                amount = currentItem.maxStack;
                source.amount = remainder;
                Debug.Log($"Часть предмета [{draggedName}] перемещена из слота {fromIdx} в слот {toIdx} (стак заполнен)");
            }
        }
        else
        {
            ItemData tempItem = currentItem;
            int tempAmount = amount;

            currentItem = source.currentItem;
            amount = source.amount;

            source.currentItem = tempItem;
            source.amount = tempAmount;

            Debug.Log($"Обмен: [{draggedName}] из слота {fromIdx} перемещен в слот {toIdx}. На его место встал [{targetName}]");
        }

        UpdateSlotUI();
        source.UpdateSlotUI();

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.UpdateUI();
        }
    }











}
