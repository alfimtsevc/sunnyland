using UnityEngine;

public class Weapone : MonoBehaviour
{
    public Transform shotpos;
    public GameObject Bullet;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Instantiate(Bullet, shotpos.transform.position, transform.rotation);    
        } 
    }
}
