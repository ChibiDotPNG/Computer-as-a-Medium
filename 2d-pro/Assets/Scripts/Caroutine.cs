using System.Collections;
using UnityEngine;

public class Caroutine : MonoBehaviour
{
    public int enemyHealth = 50;
    public float DestroyDelay = 2.0f;

    private bool isDead = false;
    private bool showDeathText = false;

    void Update()
    {
        Death();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        if (other.CompareTag("Sword"))
        {
            enemyHealth -= 10;
        }
    }

    void Death()
    {
        if (enemyHealth <= 0 && !isDead)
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
        Destroy(gameObject);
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