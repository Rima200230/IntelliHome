using UnityEngine;
using TMPro;

public class OvenLabel : MonoBehaviour
{
    public TextMeshProUGUI labelText;
    public Transform target;        // Reference to stove/oven
    public float vector_muliplicator = 0.8f;

    private string[] dots = { ".", "..", "...", "" };
    private int dotIndex = 0;
    private float timer = 0f;
    public float dotSpeed = 0.5f;   // Change every 0.5s

    private bool isActive = false;
    private string baseText = "";

    void Update()
    {
         // Billboard: face camera
        if (target != null)
        {
            transform.position = target.position + Vector3.up * vector_muliplicator; // Position
            transform.LookAt(Camera.main.transform);
            transform.Rotate(0, 180, 0);    // To face correctly
        }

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

    public void StartLabel(string action)
    {
        isActive = true;
        baseText = action;
        labelText.text = baseText + ".";
    }

    public void StopLabel()
    {
        isActive = false;
        labelText.text = "";
    }
}