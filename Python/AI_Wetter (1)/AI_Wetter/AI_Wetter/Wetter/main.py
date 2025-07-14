import os
import pandas as pd
from src.predict import get_weather_for_unity
from src.train_model import load_trained_models, evaluate_on_csv

DUMMY_CSV_PATH = "data/export.csv"
DUMMY_DATA = """lag_1_tavg,tavg_3day_avg,weekday,month,tavg,tsun,tmin,tmax,snow
11.2,12.5,3,5,13.0,160.0,9.3,17.8,0
"""

def ensure_export_csv_exists():
    if not os.path.exists(DUMMY_CSV_PATH):
        print("[WARN] export.csv nicht gefunden. Dummy-Daten werden erstellt...")
        os.makedirs("data", exist_ok=True)
        with open(DUMMY_CSV_PATH, "w") as f:
            f.write(DUMMY_DATA)
        print("[INFO] Dummy-export.csv erfolgreich gespeichert.")

def evaluate_model_accuracy():
    print("\n[INFO] Starte Modell-Evaluation...")
    models = load_trained_models()
    print("[INFO] Lade Testdaten aus export.csv...")
    df = pd.read_csv(DUMMY_CSV_PATH)

    print("[INFO] Evaluierung startet...")
    results = evaluate_on_csv(models, df)

    print("\n[ERGEBNISSE]")
    for target, metrics in results.items():
        print(f"{target}: MAE = {metrics['MAE']:.2f}, RMSE = {metrics['RMSE']:.2f}")

if __name__ == "__main__":
    print("DEBUG: main.py gestartet")

    # Schritt 1: Vorhersage für morgen
    get_weather_for_unity()

    # Schritt 2: Dummy-Daten für Modelltraining sicherstellen
    ensure_export_csv_exists()

    # Schritt 3: Modell evaluieren
    evaluate_model_accuracy()



