using UnityEngine;
using UnityEngine.XR.ARFoundation;

/// <summary>
/// Starts the native AR camera only after the visitor presses the start button.
/// Connect StartExperience to the welcome-screen button in the Inspector.
/// </summary>
public sealed class ARExperienceLauncher : MonoBehaviour
{
    [SerializeField] private ARSession arSession;
    [SerializeField] private GameObject welcomePanel;
    [SerializeField] private GameObject cameraExperiencePanel;
    [SerializeField] private GameObject demoFallbackPanel;

    private void Awake()
    {
        if (arSession != null)
            arSession.enabled = false;

        if (cameraExperiencePanel != null)
            cameraExperiencePanel.SetActive(false);
        if (demoFallbackPanel != null)
            demoFallbackPanel.SetActive(false);
    }

    // Assign this public method to the welcome button's OnClick event.
    public void StartExperience()
    {
        if (arSession == null)
        {
            ShowFallback("AR setup is unavailable. You can still explore the demo.");
            return;
        }

        if (welcomePanel != null) welcomePanel.SetActive(false);
        if (cameraExperiencePanel != null) cameraExperiencePanel.SetActive(true);

        // AR Foundation's provider initializes the device camera with the AR session.
        // The operating system may show its camera permission prompt at this point.
        arSession.enabled = true;
    }

    // Connect this to a visible "Use demo instead" button.
    public void UseDemoFallback()
    {
        if (arSession != null) arSession.enabled = false;
        if (cameraExperiencePanel != null) cameraExperiencePanel.SetActive(false);
        if (welcomePanel != null) welcomePanel.SetActive(false);
        if (demoFallbackPanel != null) demoFallbackPanel.SetActive(true);
    }

    private void ShowFallback(string message)
    {
        Debug.LogWarning(message);
        UseDemoFallback();
    }
}
