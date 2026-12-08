using UnityEngine;
using UnityEngine.InputSystem;

public class Unlockify : MonoBehaviour
{
    public GameObject Key1;
    public GameObject Key2;
    private bool Key1Collect = false;
    private bool Key2Collect = false;
    public GameObject dopen;
    private bool unlocked1 = false;
    private bool unlocked2 = false;
    public GameObject Lock1;
    public GameObject Lock2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //check for unlock req
        if (unlocked1 == true)
        {
            if (unlocked2 == true)
            {
                dopen.SetActive(true);
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //collecting
            if (other.CompareTag("Key1"))
            {
                Key1.SetActive(false);
                Key1Collect = true;
            }
            if (other.CompareTag("Key2"))
            {
                Key2.SetActive(false);
                Key2Collect = true;

            }
            //unlocking
            if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                if (other.CompareTag("Lock1"))
                {
                    if (Key1Collect == true)
                    {
                        Lock1.SetActive(false);
                        unlocked1 = true;
                        Key1Collect = false;
                    }
                }

                else if (Key2Collect == true)
                {
                    Lock1.SetActive(false);
                    unlocked1 = true;
                    Key2Collect = false;
                }
                
            }
            if (Keyboard.current.fKey.wasPressedThisFrame)
            { 
                if (other.CompareTag("Lock2"))
                {
                    if (Key1Collect == true) 
                    {
                        Lock1.SetActive(false);
                        unlocked1 = true;
                        Key1Collect = false;
                    }

                    else if (Key2Collect == true) 
                    {
                        Lock1.SetActive(false);
                        unlocked1 = true;
                        Key2Collect = false;
                    }
                }

            }

        }
    }
}
