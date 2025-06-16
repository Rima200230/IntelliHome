using UnityEngine;
using TMPro;

public class CoffeeBrewLabel : MonoBehaviour
{
    public TextMeshProUGUI brewText;
    public Transform target; // Reference to coffee machine

    private string[] dots = { ".", "..", "...", "" };
    private int dotIndex = 0;
    private float timer = 0f;
    public float dotSpeed = 0.5f; // Change every 0.5s

    private bool isBrewing = false;

    void Update()
    {
        // Billboard: face camera
        if (Camera.main != null)
        {
            transform.LookAt(Camera.main.transform);
            transform.Rotate(0, 180, 0); // To face correctly
        }

        if (isBrewing)
        {
            timer += Time.deltaTime;
            if (timer >= dotSpeed)
            {
                timer = 0f;
                dotIndex = (dotIndex + 1) % dots.Length;
                brewText.text = "Brewing" + dots[dotIndex];
            }
        }
    }

    public void StartLabel()
    {
        isBrewing = true;
        brewText.text = "Brewing.";
    }

    public void StopLabel()
    {
        isBrewing = false;
        brewText.text = "";
    }
}