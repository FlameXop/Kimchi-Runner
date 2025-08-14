using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float scrollingSpeed;

    [Header("References")]
    [SerializeField] private MeshRenderer meshRenderer;

    private void Start()
    {
        if (meshRenderer == null)
            meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Update()
    {
        meshRenderer.material.mainTextureOffset += new Vector2(scrollingSpeed * GameManager.Instance.CalculateGameSpeed() / 20 * Time.deltaTime, 0);        
    }
}
