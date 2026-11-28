using UnityEngine;
using UnityEngine.UI;

public class PanelController : MonoBehaviour
{
    public Text o2text;
    public Text hptext;

    public void UpdateUI(int hp, int o2)
    {
        o2text.text = "o2:" + o2 + "%";
        hptext.text = "hp:" + hp + "%";
    }
}
