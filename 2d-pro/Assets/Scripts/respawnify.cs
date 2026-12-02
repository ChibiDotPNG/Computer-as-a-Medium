using UnityEngine;

public class respawnify : MonoBehaviour
{
    public bool respawn = true;
    public GameObject respawninator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) ;
        {
            respawn = false;
            respawninator.SetActive(false);
        }
    }
}
