using UnityEngine;
using UnityEngine.UI;

public class ShootBar : MonoBehaviour
{
    public Image fillImage;

    public void UpdateBar(float strength)
    {
        strength = Mathf.Clamp01(strength);

        fillImage.fillAmount = strength;

        fillImage.color = Color.Lerp(
            Color.green,
            Color.red,
            strength
        );
    }
    
}
