using System.IO;
using UnityEngine;
using TMPro;

[System.Serializable]
public class PredictionData
{
    public string date;
    public float tavg;
    public float tmin;
    public float tmax;
    public float tsun;
    public float snow;
}

public class PredictionLoader : MonoBehaviour
{
    public string fileName = "prediction.json";
    public PredictionData prediction;
    public TextMeshProUGUI predictionText;

    void Start()
    {
        LoadPrediction();
        if (prediction != null)
        {
             
           string text =
         $"Vorhersage für {prediction.date}:\n" +
         $" ⮡ Temp: {prediction.tavg:F1}°C (min {prediction.tmin:F1}°C, max {prediction.tmax:F1}°C)\n" +
         $" ⮡ Sonne: {prediction.tsun:F0} min, Schnee: {prediction.snow:F1} mm";

         predictionText.text = text;
         Debug.Log("Vorhersage in UI geladen:\n" + text);
        }
    }

    void LoadPrediction()
    {
        string path = Path.Combine(Application.streamingAssetsPath, fileName);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            prediction = JsonUtility.FromJson<PredictionData>(json);
            Debug.Log("Vorhersagedaten erfolgreich geladen!");
        }
        else
        {
            Debug.LogError("prediction.json nicht gefunden: " + path);
        }
    }
}