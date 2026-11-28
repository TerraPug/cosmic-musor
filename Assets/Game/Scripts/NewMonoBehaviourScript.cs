using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public int healthpoints = 100;
    public int o2 = 75;
    public int sheild = 50;
    public float timer = 0.0f;
    public PanelController panelController;

    void Start()
    {
        if (panelController != null)
        {
            panelController.UpdateUI(healthpoints, o2);
        }
    }

    void Update()
    {
        if (healthpoints <= 0)
        {
            return;
        }

        timer += Time.deltaTime;
        if (timer >= 3.0f)
        {
            if (o2 > 0)
            {
                o2 -= 3;
                if (o2 < 0) 
                {
                    o2 = 0;
                }
            }
            else
            {
                TakeDamage(1);
            }

            timer = 0.0f;
            
            if (panelController != null)
            {
                panelController.UpdateUI(healthpoints, o2);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (healthpoints <= 0)
        {
            return;
        }

        healthpoints -= damage;

        if (healthpoints < 0)
        {
            healthpoints = 0;
        }

        if (panelController != null)
        {
            panelController.UpdateUI(healthpoints, o2);
        }

        if (healthpoints == 0)
        {
            Debug.Log("Смерть настигла тебя, конец.");
        }
    }
}
