using UnityEngine;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    [Header("Timer UI Image References")]
    public Image minuteTensImage;
    public Image minuteOnesImage;
    public Image secondTensImage;
    public Image secondOnesImage;

    [Header("Number Sprites (0-9)")]
    public Sprite[] numberSprites; // Drag your num0 through num9 sprites here in order!

    private float elapsedTime = 0f;
    private bool isTiming = true;

    void Update()
    {
        if (isTiming)
        {
            elapsedTime += Time.deltaTime;

            int totalSeconds = Mathf.FloorToInt(elapsedTime);
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;

            int mTens = minutes / 10;
            int mOnes = minutes % 10;
            int sTens = seconds / 10;
            int sOnes = seconds % 10;

            UpdateDigit(minuteTensImage, mTens);
            UpdateDigit(minuteOnesImage, mOnes);
            UpdateDigit(secondTensImage, sTens);
            UpdateDigit(secondOnesImage, sOnes);
        }
    }

    void UpdateDigit(Image img, int digitValue)
    {
        if (img != null && numberSprites != null && digitValue >= 0 && digitValue < numberSprites.Length)
        {
            img.sprite = numberSprites[digitValue];
            img.gameObject.SetActive(true);
        }
    }

    public void StopTimer()
    {
        isTiming = false;
    }
}