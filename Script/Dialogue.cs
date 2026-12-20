using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;


public class Dialogue : MonoBehaviour
{

    [SerializeField] private GameObject dialogueCanvas;

    [SerializeField] private TMP_Text speakerText;

    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Image potraitImage;
    [SerializeField] private string[] speaker;   
    [SerializeField] [TextArea] private string[] dialogueWords;
    
    [SerializeField] private Sprite[] potraits;

    public GameObject UIInteraction;
    public AudioClip dialogueNpcSFX;
    private bool dialogueActivated;
    private int step;
    AudioSource SFX;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UIInteraction.SetActive(false);
        SFX = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.I) && dialogueActivated == true)
        {

            if(step >=speaker.Length)
            {
                dialogueCanvas.SetActive(false);
                step = 0;
            }
            else
            {
                dialogueCanvas.SetActive(true);
                Debug.Log("Dialogue button pressed");
                speakerText.text = speaker[step];
                dialogueText.text = dialogueWords[step];
                potraitImage.sprite = potraits[step];
                step += 1;
                SFX.PlayOneShot(dialogueNpcSFX);
            }
            
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            dialogueActivated = true;
            UIInteraction.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        dialogueActivated = false;
        UIInteraction.SetActive(false);
        dialogueCanvas.SetActive(false);
    }
}
