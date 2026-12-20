using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KeyManager : MonoBehaviour
{

    public int keyCount;
    public TMP_Text keyText;
    public GameObject door;
    private bool doorDestroyed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        keyText.text = " : " + keyCount.ToString() + " /  4";

        if(keyCount == 4 && !doorDestroyed)
        {
            Destroy(door);
            doorDestroyed = true;
        }
    }
}
