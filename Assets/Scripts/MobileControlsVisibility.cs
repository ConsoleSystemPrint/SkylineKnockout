using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MobileControlsVisibility : MonoBehaviour
{
    public GameObject[] touchOnlyControls;
    public bool showInEditor;

    private bool lastVisible;
    private bool hasAppliedVisibility;

    private void Awake()
    {
        ApplyVisibility();
    }

    private void OnEnable()
    {
        ApplyVisibility();
    }

    private void Update()
    {
        ApplyVisibility();
    }

    private void ApplyVisibility()
    {
        bool visible = ShouldShowTouchControls();
        if (hasAppliedVisibility && visible == lastVisible && Application.isPlaying)
        {
            return;
        }

        hasAppliedVisibility = true;
        lastVisible = visible;
        if (touchOnlyControls != null)
        {
            foreach (GameObject control in touchOnlyControls)
            {
                if (control != null)
                {
                    control.SetActive(visible);
                }
            }
        }

        if (!visible)
        {
            MobileControls controls = GetComponent<MobileControls>();
            if (controls != null)
            {
                controls.ClearInput();
            }
        }
    }

    private bool ShouldShowTouchControls()
    {
#if UNITY_EDITOR
        return showInEditor;
#else
        return Application.isMobilePlatform;
#endif
    }
}
