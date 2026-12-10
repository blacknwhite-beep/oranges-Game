using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider slider;

    private void Awake()
    {
        // The slider can be re-created on respawn/scene reload; fall back to the
        // one on this GameObject rather than holding a destroyed reference.
        if (slider == null)
            slider = GetComponent<Slider>();
    }

    // A Slider writes to its internal Image (targetGraphic) when its value
    // changes. If that Image was destroyed the write throws
    // MissingReferenceException, so check both before touching the slider.
    private bool SliderUsable()
    {
        return slider != null && slider.targetGraphic != null;
    }

    public void SetMaxHealth(int health)
    {
        if (!SliderUsable()) return;
        slider.maxValue = health;
        slider.value = health;
    }

    public void SetHealth(int health)
    {
        if (!SliderUsable()) return;
        slider.value = health;
    }
}
