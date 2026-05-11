using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public HealthLivesController target;
    public Image fill;
    public Text label;
    public string displayName = "PLAYER";

    private void OnEnable()
    {
        Bind();
    }

    private void OnDisable()
    {
        Unbind();
    }

    public void SetTarget(HealthLivesController newTarget)
    {
        Unbind();
        target = newTarget;
        Bind();
        Refresh();
    }

    private void Bind()
    {
        if (target == null)
        {
            return;
        }

        target.HealthChanged += HandleHealthChanged;
        target.LivesChanged += HandleLivesChanged;
        Refresh();
    }

    private void Unbind()
    {
        if (target == null)
        {
            return;
        }

        target.HealthChanged -= HandleHealthChanged;
        target.LivesChanged -= HandleLivesChanged;
    }

    private void HandleHealthChanged(HealthLivesController who, int current, int max)
    {
        Refresh();
    }

    private void HandleLivesChanged(HealthLivesController who, int lives)
    {
        Refresh();
    }

    private void Refresh()
    {
        if (target == null)
        {
            if (fill != null)
            {
                fill.fillAmount = 0f;
            }

            if (label != null)
            {
                label.text = displayName;
            }

            return;
        }

        if (fill != null)
        {
            fill.fillAmount = target.MaxHealth > 0 ? (float)target.CurrentHealth / target.MaxHealth : 0f;
        }

        if (label != null)
        {
            label.text = displayName + "  HP " + target.CurrentHealth + "/" + target.MaxHealth + "  LIVES " + target.CurrentLives;
        }
    }
}
