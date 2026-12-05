using UnityEngine;

public class Crystals : MonoBehaviour

{
    public enum CrystalType { Grow, Shrink }
    public CrystalType crystalType;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();

if (crystalType == CrystalType.Grow)
{
    other.transform.localScale = new Vector3(6f, 6f, 1f);
    player.isBig = true;
}
else if (crystalType == CrystalType.Shrink)
{
    other.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
    player.isBig = false;
}
            Destroy(gameObject);
        }
    }
    
}
