using UnityEditor;
using UnityEngine;

public class uwin : MonoBehaviour
{
    public GameObject Mean1;
    public GameObject wintxt;
    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (!Mean1.activeInHierarchy)
        {
            player.SetActive(false);
            wintxt.SetActive(true);
        }
    }
}
