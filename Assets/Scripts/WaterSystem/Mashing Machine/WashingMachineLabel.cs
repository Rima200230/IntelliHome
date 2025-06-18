using UnityEngine;
using TMPro;

/// Displays a floating label above the washing machine with animated dots.
/// This is used to visualize the current washing stage (e.g., "Washing", "Spinning").
public class WashingMachineLabel : MonoBehaviour
{
    // Reference to the TextMeshPro UI text element to update
    public TextMeshProUGUI labelText;

    // Reference to the washing machine's transform for positioning
    public Transform target;

    private string[] dots = { ".", "..", "...", "" };

    private int dotIndex = 0;
    private float timer = 0f;

    // Time in seconds between each dot animation step
    public float dotSpeed = 0.5f;

    private string baseText = "";  // Base text (e.g., "Washing", "Drying")
    private bool isActive = false; // Whether the label should currently animate

    void Update()
    {
        // Follow the washing machine in 3D space
        if (target != null)
        {
            // Position label above the machine
            transform.position = target.position + Vector3.up * 1.5f;

            // Rotate to face the main camera (billboard effect)
            transform.LookAt(Camera.main.transform);
            transform.Rotate(0, 180, 0);
        }

        // Animate the dots if the label is active
        if (isActive)
        {
            timer += Time.deltaTime;
            if (timer >= dotSpeed)
            {
                timer = 0f;
                dotIndex = (dotIndex + 1) % dots.Length;
                labelText.text = baseText + dots[dotIndex];
            }
        }
    }

    /// Activates the label with specified base text.
    public void StartLabel(string text)
    {
        baseText = text;
        labelText.text = baseText + "."; // Start with one dot
        isActive = true;
    }

    /// Hides the label and stops animation.
    public void StopLabel()
    {
        isActive = false;
        labelText.text = "";
    }
}