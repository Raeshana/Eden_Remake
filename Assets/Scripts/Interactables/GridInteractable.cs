using UnityEngine;
using UnityEngine.InputSystem;

public class GridInteractable : MonoBehaviour, IInteractable
{
    private enum state
    {
        placeMode,
        notPlaceMode
    }

    private string text;
    public GameObject cube, blockPrefab;
    public Grid grid;
    private state currState;

    [SerializeField] ShopController shopController;

    private PlayerMovement player;

    private SoundManager soundManager;
    
    void Awake()
    {
        currState = state.notPlaceMode;
        cube.SetActive(false);
        Debug.Log("Place mode off");
        // shopController = GameObject.FindWithTag("ShopController").GetComponent<ShopController>();
        player = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
        soundManager = GameObject.FindWithTag("SoundManager").GetComponent<SoundManager>();
    }

    public string InteractionText
    {
        get { return text; }
    }

    // Update is called once per frame
    void Update()
    {
        if (player.isPlacing) currState = state.placeMode;
        else currState = state.notPlaceMode;
    }

    public void EnterPlaceMode()
    {       
        currState = state.placeMode;
        cube.SetActive(true);
        player.isPlacing = true;
    }

    // Ref https://youtube.com/shorts/VPPRoNW6TQs?si=E6Ad0sVxuwwpvdZ6
    // interactable
    public void Hover(Vector3 hitPoint)
    {
        // Debug.Log("hover " + hitPoint + " state " + currState);
        switch (currState)
        {
            case state.placeMode:
                // Debug.Log("In place mode");
                // cube.GetComponent<MeshFilter>().mesh = blockPrefab.mesh;
                text = "Press E to place object or R to rotate object";
                Vector3Int cellPosition = grid.WorldToCell(hitPoint);
                cube.transform.position = grid.GetCellCenterWorld(cellPosition);
                
                if (Keyboard.current.rKey.wasPressedThisFrame)
                {
                    cube.transform.rotation *= Quaternion.Euler(0, 90, 0);
                    player.blockPrefab.transform.rotation *= Quaternion.Euler(0, 90, 0);
                    soundManager.Playsfx(soundManager.furniture);
                }
                break;

            case state.notPlaceMode:
                // Debug.Log("Not in place mode");
                text = "";
                break;
        }
    }

    // interactable
    public void Interact(Vector3 hitPoint)
    {
        // Debug.Log("interqact " + hitPoint + " state " + currState);

        switch (currState)
        {
            case state.placeMode:

                cube.SetActive(false);
                Instantiate(player.blockPrefab, cube.transform.position, Quaternion.identity);
                text = "Placement successful.";
                // transition to not place mode
                currState = state.notPlaceMode;
                Debug.Log("not in place mode anymore");
                player.isPlacing = false;
                soundManager.Playsfx(soundManager.furniture);
                //turn shop back on-- I don't like this
                // shopController.ShopOn();
                break;
            
            case state.notPlaceMode:
                text = "";
                break;
        }
    }
}
