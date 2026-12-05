using UnityEngine;
using TMPro;

public class StorySubtitles : MonoBehaviour
{
    public TextMeshProUGUI storyText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(ShowStory());
    }
    System.Collections.IEnumerator ShowStory()
    {
        storyText.text = "Long ago, deep within an ancient temple, \n a young baby dragon suddenly woke up.";
        yield return new WaitForSeconds(8f);
        storyText.text = "The dragon did not know\nhow it got there.";
        yield return new WaitForSeconds(5f);
        storyText.text = "All around it were mysterious passages,\nhidden doors, and magical crystals with sreange powers.";
        yield return new WaitForSeconds(8f);
        storyText.text = "Some crystals could make the dragon grow larger,\nwhile others could make it smaller.";
        yield return new WaitForSeconds(7f);
        storyText.text = "To escape the temple,\nthe baby dragon must solve puzzles.";
        yield return new WaitForSeconds(4f);
        storyText.text = "Overcome obstacles,\nand find the path forward.";
        yield return new WaitForSeconds(4f);
        storyText.text = "The journey will not be easy.";
        yield return new WaitForSeconds(3f);
        storyText.text = "But with courage, determination \nand a little bit of magic..";
        yield return new WaitForSeconds(5f);
        storyText.text = "Freedom awaits beyond\nthe temple walls.";
        yield return new WaitForSeconds(3f);
        storyText.text = "The adventure begins now!.";
        yield return new WaitForSeconds(5f);

        }
}
