using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DialogueController : MonoBehaviour
{
    // Ref. https://discussions.unity.com/t/how-to-display-a-struct-field-in-inspector/425441/3
    [System.Serializable] 
    public struct Dialogue
    {
        public string[] lines;
        public string speaker;

        [HideInInspector]
        public int speaker_line;
    }

    [SerializeField] TMP_Text text;
    [SerializeField] TMP_Text speaker;
    [SerializeField] SceneController sceneController;
    private SoundManager soundManager;
    private int curr_line;
    public Dialogue[] dialogue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        soundManager = GameObject.FindWithTag("SoundManager").GetComponent<SoundManager>();
        if (!soundManager) Debug.Log("Can't find sound manager");

        curr_line = 0;
        dialogue[curr_line].speaker_line = 0; 
        PlayLine();
    }

    // Update is called once per frame
    void Update()
    {
        // Press Space to dialogue things
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            PlayLine();
        }
    }

    void PlayLine()
    {
        int line_num = dialogue[curr_line].speaker_line;

        if (line_num >= dialogue[curr_line].lines.Length) {
            // Debug.Log("dialogue[curr_line].lines.Length: " + dialogue[curr_line].lines.Length);
            curr_line++;

            if (curr_line >= dialogue.Length) {
                // Debug.Log("dialogue.Length: " + dialogue.Length);
                if (SceneManager.GetActiveScene().buildIndex == 2) {
                    sceneController.SkipButton();
                }
                else
                {
                    sceneController.LoadMainMenu();
                }
                return;
            }

            dialogue[curr_line].speaker_line = 0;
            line_num = 0;
        }

        // populate
        text.text = dialogue[curr_line].lines[line_num];
        speaker.text = dialogue[curr_line].speaker;

        // increment
        dialogue[curr_line].speaker_line++;
    }
}
