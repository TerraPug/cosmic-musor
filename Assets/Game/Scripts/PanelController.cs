using UnityEngine;
using UnityEngine.UI;

public class PanelController : MonoBehaviour
{
    public Text o2text;
    public Text hptext;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        o2text.text = "o2:100%";
        hptext.text = "hp:100%";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
