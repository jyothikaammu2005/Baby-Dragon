using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public PlatformRise movingPlatform;
    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Box"))
        {
           
            movingPlatform.RisePlatform();
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

}
