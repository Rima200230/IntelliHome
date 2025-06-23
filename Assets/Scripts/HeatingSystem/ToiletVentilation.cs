using UnityEngine;
using System;

public class ToiletVentilation : MonoBehaviour
{
    // Visual and sound components
    public Renderer coverRenderer;
    public AudioSource fanSound;
    public HVACLogger logger;
    public LightInteraction roomPresence;

    // Glow color settings
    public Color offColor = Color.white;
    public Color onColor = Color.cyan;
    public float glowSpeed = 2f;

    // Ventilation data
    public float ventPowerWatt = 100f;
    public string roomName = "Toilet";

    // Internal state tracking
    private bool fanOn = false;
    private DateTime? startTime = null;

    void Update()
    {
        // Check if someone is inside the room
        bool someoneInside = roomPresence != null && roomPresence.playersInRoom > 0;

        // Turn on the fan if someone enters
        if (someoneInside && !fanOn)
        {
            ToggleFan(true, "Presence");
        }
        // Turn off the fan if no one is inside anymore
        else if (!someoneInside && fanOn)
        {
            ToggleFan(false, "Exit");
        }

        // Animate the emission color
        AnimateEmission();
    }

    // Turn the fan on or off, log usage and play sound
    void ToggleFan(bool on, string trigger)
    {
        fanOn = on;

        if (on)
        {
            startTime = TimeManager.Instance.GetGameTime();

            if (fanSound != null && !fanSound.isPlaying)
                fanSound.Play();

            Debug.Log($"🌀 Toilet Fan ON | Triggered by: {trigger}");
        }
        else
        {
            if (fanSound != null && fanSound.isPlaying)
                fanSound.Stop();

            DateTime now = TimeManager.Instance.GetGameTime();

            if (startTime.HasValue)
            {
                float durationHours = (float)(now - startTime.Value).TotalHours;
                float usedPower = ventPowerWatt * durationHours;

                // Log the fan usage with placeholder environment values
                logger?.LogHVACUsage(
                    startTime.Value, now,
                    "VentilationPanel", roomName,
                    usedPower, trigger, "Auto", 0f, 0f, 0f
                );
            }

            startTime = null;
            Debug.Log("🛑 Toilet Fan OFF");
        }
    }

    // Animate the glowing effect on the cover when the fan is running
    void AnimateEmission()
    {
        if (coverRenderer == null) return;

        float intensity = fanOn ? (Mathf.Sin(Time.time * glowSpeed) + 1f) / 2f : 0f;
        Color glow = Color.Lerp(offColor, onColor, intensity) * (fanOn ? 2f : 0f);
        coverRenderer.material.SetColor("_EmissionColor", glow);
    }

    // These are now added so ToiletPresence can call them
    public void TurnOnFan()
    {
        if (!fanOn)
            ToggleFan(true, "Presence Trigger");
    }

    public void TurnOffFan()
    {
        if (fanOn)
            ToggleFan(false, "Exit Trigger");
    }
}
