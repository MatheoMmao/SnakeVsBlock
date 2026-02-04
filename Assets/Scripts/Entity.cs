using TMPro;
using UnityEngine;

public class Entity : MonoBehaviour
{
    public TMP_Text lifeText;
    public int life;

    public delegate void OnDeath();
    public OnDeath onDeath;

    public bool DestroyOnDeath = true;

    private void Start()
    {
        if (lifeText)
        {
            lifeText.text = life.ToString();
        }
    }

    public void TakeDamage(int damage = 1)
    {
        life -= damage;

        if (lifeText)
        {
            lifeText.text = life.ToString();
        }

        if (life<=0)
        {
            onDeath?.Invoke();

            if (DestroyOnDeath)
            {
                Destroy(gameObject);
            }
        }
    }

    public void AddLife(int amount)
    {
        life += amount;

        if (lifeText)
        {
            lifeText.text = life.ToString();    
        }
    }
}
