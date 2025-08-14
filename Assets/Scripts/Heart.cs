using UnityEngine;

public class Heart : MonoBehaviour
{
    [SerializeField] private Sprite heartOn;
    [SerializeField] private Sprite heartOff;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private int liveNumber;

    private void Start()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();        
    }

    private void Update()
    {
        if (GameManager.Instance.lives >= liveNumber)   
            spriteRenderer.sprite = heartOn;
        else
            spriteRenderer.sprite = heartOff;
    }
}
