using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PaintLayers : MonoBehaviour
{
    public Image[] layers;               // layer1, layer2, layer3 in order
    public float paintSpeed = 0.15f;     // fill per second while holding (0.15 = ~7 seconds)
    public AudioSource brushSound;
    public int testLayer = 1;
    
    public GameObject thoughtBubble;
    public TMP_Text thoughtText;
    public GameObject nextButton;
    public string[] prompts;
    
    private int newest;
    private bool finished;

    void Start()
    {
        nextButton.SetActive(false );            

        if (layers == null || layers.Length == 0)
            return;

        int layerValue = ClueManager.layer > 0 ? ClueManager.layer : testLayer;
        newest = Mathf.Clamp(layerValue - 1, 0, layers.Length - 1); 

        for (int i = 0; i < layers.Length; i++)
        {
            layers[i].gameObject.SetActive(true);
            layers[i].fillAmount = (i < newest) ? 1f : 0f;
        }

        if (thoughtBubble != null) thoughtBubble.SetActive(false);
    }

    void Update()
    {
        if (layers == null || layers.Length == 0 || finished) return;

        Image current = layers[newest];
        bool painting = Mouse.current != null && Mouse.current.leftButton.isPressed;
        if (painting)
        {
            current.fillAmount += paintSpeed * Time.deltaTime;
        }

        // brush sound only while holding
        if (brushSound != null)
        {
            if (painting && !brushSound.isPlaying) brushSound.Play();
            if (!painting && brushSound.isPlaying) brushSound.Pause();
        }

        if (current.fillAmount >= 1f)
        {
            current.fillAmount = 1f;
            finished = true;
            if (brushSound != null) brushSound.Stop();
            ShowPrompt();
            nextButton.SetActive(true);            
        }
    }

    void ShowPrompt()
    {
        if (thoughtBubble == null || thoughtText == null)
            return;
        if (prompts == null || newest >= prompts.Length)
            return;

        thoughtText.text = prompts[newest];
        thoughtBubble.SetActive(true);
    }
}