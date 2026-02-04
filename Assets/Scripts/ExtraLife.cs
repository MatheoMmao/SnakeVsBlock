using TMPro;
using UnityEngine;

public class ExtraLife : MonoBehaviour
{
    public int extraLife;

    [SerializeField]
    TMP_Text lifeText;

    private void Start()
    {
        lifeText.text = extraLife.ToString();
    }
}
