using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ShopSlotController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private ShopController shopController;
    private MoneyController moneyController;

    [Header("Reference the shop slot prefab children here")]
    [SerializeField] TMP_Text itemName;
    [SerializeField] Image itemImage;
    [SerializeField] TMP_Text itemCostSlot;
    [SerializeField] GameObject toolTip;
    [SerializeField] Button itemButton;

    private GameObject playerGO;
    private Stat hungerStat;
    // private Stat satisfactionStat;

    private GridInteractable grid;

    [Header("Shopitem prefab used for debugging")]
    [SerializeField] ShopItem shopItemPopulated;

    [HideInInspector]
    private PlayerMovement playerMovement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Find the money controller
        // shopControllerGO = GameObject.FindWithTag("ShopController");
        moneyController = GameObject.FindWithTag("MoneyController").GetComponent<MoneyController>();
        shopController = GameObject.FindWithTag("ShopController").GetComponent<ShopController>();

        // Find the player and their stats
        playerGO = GameObject.FindWithTag("Player");
        hungerStat = playerGO.GetComponent<HungerStat>();
        // satisfactionStat = playerGO.GetComponent<SatisfactionStat>();

        // get grid
        grid = GameObject.FindWithTag("Grid").GetComponent<GridInteractable>();

        // player
        playerMovement = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
    }

    void Update()
    {
    }

    /// <summary>
    /// Checks if the player has adequate money to buy shop item
    /// If they do, subtracts the shop item cost from their money
    /// If they don't, displays error message
    /// </summary>
    public void purchaseFromShopSlot()
    {
        if (moneyController.buyFromShop(shopItemPopulated.itemCost))
        {
            // If the item is an upgrade, decrease hunger rate
            if (shopItemPopulated.isUpgrade)
            {
                hungerStat.DecreaseStatDepletion(shopItemPopulated.saturationModifier);                    
            }
            // Disable button-- the people are against this!
            // itemButton.interactable = false; 

            // In both cases, place item
            PlaceItem();
        }
        else
        {
            Debug.Log("You have inadequate money to purchase " + shopItemPopulated.name);
            // play cant buy sound
            // shake text animation
        }
    }

    private void PlaceItem()
    {
        // Debug.Log("Trying to place item");
        // turn off shop
        shopController.ShopOff();

        // turn on grid 
        grid.EnterPlaceMode();
        
        // ref bought object
        // grid.cube = shopItemPopulated.itemGO;
        grid.blockPrefab = shopItemPopulated.itemGO;

        playerMovement.blockPrefab = shopItemPopulated.itemGO;
    }

    /// <summary>
    /// Called by shop controller
    /// Fills in shop slot with info stored in the item SO
    /// </summary>
    public void populateShopItem(ShopItem shopItem)
    {
        itemName.text = shopItem.itemName;
        itemImage.sprite = shopItem.itemImage;
        itemCostSlot.text = "$" + shopItem.itemCost;
        toolTip.GetComponentInChildren<TMP_Text>().text = "" + shopItem.toolTip;

        shopItemPopulated = shopItem;
    }

    // Ref https://docs.unity3d.com/2019.1/Documentation/ScriptReference/EventSystems.IPointerEnterHandler.html
    //Detect if the Cursor starts to pass over the GameObject
    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        //Output to console the GameObject's name and the following message
        // Debug.Log("Cursor Entering " + name + " GameObject");
        toolTip.gameObject.SetActive(true);
    }

    // Ref https://docs.unity3d.com/2019.1/Documentation/ScriptReference/EventSystems.IPointerEnterHandler.html
    //Detect if the Cursor starts to pass over the GameObject
    public void OnPointerExit(PointerEventData pointerEventData)
    {
        //Output to console the GameObject's name and the following message
        // Debug.Log("Cursor Entering " + name + " GameObject");
        toolTip.gameObject.SetActive(false);
    }
}
