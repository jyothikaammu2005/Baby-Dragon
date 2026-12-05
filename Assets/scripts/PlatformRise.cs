using UnityEngine;

public class PlatformRise : MonoBehaviour
{
    private bool moveUp = false;
    public float moveSpeed = 2f;
    public float riseHeight = 5f;
    private Vector3 targetPosition;  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetPosition = transform.position + Vector3.up * riseHeight;
    }

    // Update is called once per frame
    void Update()
    {
        if (moveUp)
        
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        }
        
    }
    public void RisePlatform()
    {
        moveUp = true;
    }
}
