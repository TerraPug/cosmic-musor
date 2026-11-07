using UnityEngine;
using UnityEngine.UI;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public int healthpoints = 100;
    public int o2 = 75;
    public int sheild = 50;
    public float timer = 0.0f;
    public int hptext;
    public int o2text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        hptext = healthpoints;
        o2text = o2;
        
        if(o2<=0.0f)
        {
            healthpoints = healthpoints - 100;
            Debug.Log(healthpoints);
        }
        timer = timer + Time.deltaTime;
        if(timer>=3.0f)
        {
            o2 = o2 - 3;
            timer = 0.0f;
            Debug.Log(o2);
        }
        
    }
}
