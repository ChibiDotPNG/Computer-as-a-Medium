using TMPro;
using UnityEngine;
using System.Collections;

public class EVILHEALTH : MonoBehaviour
{
    public int health = 10;
    public TMP_Text healthText;
    public GameObject EVILGUY;
    public float DestroyDelay = 2.0f;
    private bool isDead = false;
    private bool showDeathText = false;
    void Start()
    {
        healthText.text = "Health: " + health;
    }

    // Update is called once per frame
    void Update()
    {
        Death();

        healthText.text = "Health: " + health;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        if (other.CompareTag("bullet"))
        {
            health -= 1;

        }
    }

    void Death()
    {
        if (health <= 0 && !isDead)
        {
            isDead = true;
            GetComponent<Collider2D>().enabled = false;
            StartCoroutine(DeathRoutine());
        }
    }

    IEnumerator DeathRoutine()
    {
        showDeathText = true;
        yield return new WaitForSeconds(DestroyDelay);
        EVILGUY.SetActive(false);
    }

    void OnGUI()
    {
        if (showDeathText)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 28;
            style.alignment = TextAnchor.MiddleCenter;

            GUI.Label(new Rect(Screen.width / 2f - 200, Screen.height / 2f - 25, 400, 50), "why would you kill me?", style);
        }
    }
}
