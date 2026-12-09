using UnityEngine;

public class Mean_Down : MonoBehaviour
{
    public GameObject Mean1;
    public GameObject Mean2;
    public GameObject Mean3;
    public GameObject Mean4;
    public GameObject dopen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!Mean1.activeInHierarchy)
        {
            if (!Mean2.activeInHierarchy)
            {
                if (!Mean4.activeInHierarchy)
                {
                    if (!Mean4.activeInHierarchy)
                    {
                        dopen.SetActive(true);
                    }
                }
            }
        }
    }
}
