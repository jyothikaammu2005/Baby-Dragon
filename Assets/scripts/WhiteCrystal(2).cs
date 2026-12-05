using UnityEngine;

public class WhiteCrystal2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            other.transform.localScale = new Vector3(3f, 2.5f, 1f);
            player.isBig = false;
            player.jumpForce = 15f;
            
            Destroy(gameObject);
        
    }
}
}
