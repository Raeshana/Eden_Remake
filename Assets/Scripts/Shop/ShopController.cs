using UnityEngine;
using UnityEngine.Events;
using TMPro;
using System.Collections.Generic;

public class ShopController : MonoBehaviour
{
    [Header("Reference the shop item slots here")]
    [SerializeField] GameObject[] shopItemSlots;
    [SerializeField] int numSlots;

    [Tooltip("Insert scriptable objects for all shop items here")]
    [SerializeField] ShopItem emptyShopItem;
    [SerializeField] ShopItem[] shopItems;
    private List<ShopItem> decorItems = new List<ShopItem>();
    private List<ShopItem> upgradeItems = new List<ShopItem>();

    [Tooltip("Reference shop text here (changes depending on type of shop)")]
    [SerializeField] TMP_Text shopText;

    [Tooltip("Reference crosshairs here (hidden when shop open)")]
    [SerializeField] GameObject crossHairs;

    private MoneyController moneyController;
    private GameObject playerGO;
    private Stat hungerStat;
    // private Stat satisfactionStat;
    private float actualStat;

    private int pageNum;
    public bool isPaused;
    // UnityEvent shopIsOpen;

    private SoundManager soundManager;

    void Awake()
    {
        // Find the money controller
        moneyController = GetComponent<MoneyController>();

        soundManager = GameObject.FindWithTag("SoundManager").GetComponent<SoundManager>();

        // Find the player and their stats
        playerGO = GameObject.FindWithTag("Player");
        hungerStat = playerGO.GetComponent<HungerStat>();
        actualStat = hungerStat.statDecrease;
        // satisfactionStat = playerGO.GetComponent<SatisfactionStat>();

        // Separate decor and upgrade items
        // int decorNum = 0;
        // int upgradeNum = 0;
        for (int i = 0; i < numSlots; i++)
        {
            // Debug.Log("entering list population loop");
            if (shopItems[i].isUpgrade)
            { // add to the upgrades array
                Debug.Log("shopitem: " + shopItems[i]);
                upgradeItems.Add(shopItems[i]);
                // Debug.Log("Successfully added " + shopItems[i] + " to upgrades");
            }
            else
            { // add to the decor array
                decorItems.Add(shopItems[i]);
                // Debug.Log("Successfully added " + shopItems[i] + " to decor");
            }
            // Debug.Log("exiting list population loop");
        }

        // Load first shop page
        pageNum = 0;
        populateDecor();

        // Hide shop when game starts
        isPaused = false;
        ShopOff();
        // if (shopIsOpen == null)
        //     shopIsOpen = new UnityEvent();

        // shopIsOpen.AddListener(toggleShop);
    }

    public void populateDecor()
    {
        populateShop(decorItems);
        shopText.text = "Decor Shop";
    }

    /// <summary>
    /// Called when buttons/ hotkeys are pressed
    /// </summary>
    private void populateShop(List<ShopItem> list)
    {
        ShopOn();
        loadShopPage(list);
    }

    /// <summary>
    /// Is the shop visible or not?
    /// Pauses game when the player opens the shop
    /// Does not pause timers on stats
    /// Toggles mouse cursor as well
    /// </summary>
    public void ShopOn()
    {
        isPaused = true;
        gameObject.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        crossHairs.SetActive(false);
    }

    public void ShopOff()
    {
        isPaused = false;
        gameObject.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        crossHairs.SetActive(true);
    }

    /// <summary>
    /// Is the shop visible or not?
    /// Pauses game when the player opens the shop (!)
    /// Does not pause timers on stats
    /// Toggles mouse cursor as well
    /// </summary>
    // public void toggleShop()
    // {
    //     // Debug.Log("Shop callback called");
    //     isPaused = !isPaused;
    //     gameObject.SetActive(isPaused);
    //     Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
    //     Cursor.visible = isPaused;
    //     crossHairs.SetActive(!isPaused);
    //     // hungerStat.statDecrease = isPaused ? 0 : actualStat;
    //     // if (isPaused == true) Debug.Log("Paused");
    //     // else Debug.Log("Unpaused");
    // }

    public void NextPage()
    {
        soundManager.Playsfx(soundManager.click);
        pageNum++;
        loadShopPage(decorItems);
    }

    public void BackPage()
    {
        soundManager.Playsfx(soundManager.click);
        if (pageNum > 0) {
            pageNum--;
            loadShopPage(decorItems);
        }
    }

    /// <summary>
    /// Load shop page, depending on type of shop
    /// </summary>
    /// <param name="pageNum"></param>
    private void loadShopPage(List<ShopItem> list)
    {
        if(list == null) Debug.Log("LIST NULL IN LOAD PAGE");

        for(int i = 0; i < shopItemSlots.Length; i++)
        {
            ShopSlotController shopSlotController = shopItemSlots[i].GetComponent<ShopSlotController>();

            int num = i + (pageNum * shopItemSlots.Length);
            Debug.Log("i: " + i + " pageNum: " + pageNum + "num: " + num);
            if (num < list.Count)
            {
                shopSlotController.populateShopItem(list[num]);   
            }
            else
            {
                shopSlotController.populateShopItem(emptyShopItem);
            }
        }
    }
}
