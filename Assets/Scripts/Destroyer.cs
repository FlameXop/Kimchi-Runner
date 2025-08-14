using UnityEngine;

public class Destroyer : MonoBehaviour
{
    [SerializeField] private float destroyGameobjectPosition = 15f;

    private void Update()
    {
        if (transform.position.x < -destroyGameobjectPosition)
            Destroy(gameObject);        
    }    
}
