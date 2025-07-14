from preprocess import load_weather_data
import pandas as pd
import os

# Basisverzeichnis vom aktuellen Skript aus berechnen
current_dir = os.path.dirname(os.path.abspath(__file__))
project_root = os.path.dirname(current_dir)

# Pfade anpassen
input_path = os.path.join(project_root, "raw_data", "export.csv")
output_path = os.path.join(project_root, "data", "editedExport.csv")

# Daten laden und vorbereiten
df = load_weather_data(input_path)

# Speichern
df.to_csv(output_path, index=False)
print(f"[OK] export.csv wurde erfolgreich generiert unter: {output_path}")
