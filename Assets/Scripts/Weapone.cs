using UnityEngine;

public class Weapone : MonoBehaviour
{
    public AudioSource plaudio;
    public AudioClip ShotSound;
    public Transform shotpos;
    public GameObject Bullet;
    public float FireRate = 0.3f;
    private float NextFireTime = 0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) || Input.GetButtonDown("Fire1")&&Time.time>=NextFireTime)
        {
            Instantiate(Bullet, shotpos.transform.position, transform.rotation);
            NextFireTime = Time.time + FireRate;
            plaudio.PlayOneShot(ShotSound);
        } 
    }
}
