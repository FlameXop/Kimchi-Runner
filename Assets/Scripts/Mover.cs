using UnityEngine;

public class Mover : MonoBehaviour
{
    private void Update()
    {
        transform.position += Vector3.left * GameManager.Instance.CalculateGameSpeed() * Time.deltaTime;        
    }
}
