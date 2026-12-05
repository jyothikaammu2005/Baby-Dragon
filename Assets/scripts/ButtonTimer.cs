using UnityEngine;

public class ButtonTimer : MonoBehaviour
{
    public GameObject adventureButton;
    public AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource=GetComponent<AudioSource>();
        adventureButton.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!audioSource.isPlaying)
        {
            adventureButton.SetActive(true);
        }
    }
}
