using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    public GameObject Weapon;
    public Transform WeaponSpawnpoint;
    public bool canAttack = true;
    public bool weaponHeld = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       if(Input.GetMouseButtonDown(0) && weaponHeld == true)
       {
             Attack();
       } 
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Weapon01"))
        {
            weaponHeld = true;
            Debug.Log("weaponheldtrue");
        }
    }
    
    void OnCollisionExit(Collision collision)
    {
        if(collision.gameObject.CompareTag("Weapon01"))
        {
            weaponHeld = false;
            Debug.Log("weaponheldfalse");
        }
    }

    void Attack()
    {

    }
}
