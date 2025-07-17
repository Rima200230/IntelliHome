import os
import sys
import joblib
import pandas as pd
import warnings
import platform

warnings.filterwarnings("ignore", category=UserWarning)

#  Projektpfade
current_dir = os.path.dirname(os.path.abspath(__file__))
project_root = os.path.dirname(current_dir)
sys.path.append(os.path.join(project_root, "src"))

from preprocess import load_water_data
from train_model import save_models

#  Modell einmal laden
_model = None
MODEL_PATH = os.path.join(project_root, "models", "water_models.joblib")

def load_model_once():
    global _model
    if _model is None:
        if os.path.exists(MODEL_PATH):
            _model = joblib.load(MODEL_PATH)
        else:
            _model = save_models()
    return _model

def predict_tomorrow(game_date_str):
    model = load_model_once()

    #  Unity-Spielzeit übernehmen
    try:
        game_date = pd.to_datetime(game_date_str)
    except Exception as e:
        print(" Ungültiges Datum übergeben von Unity:", e)
        return

    tomorrow = game_date + pd.Timedelta(days=1)

    #  Vergangene Daten laden
    #raw_log = os.path.join(project_root, "raw_data", "water_log.csv")
    if platform.system() == "Windows":
        base_local = os.getenv('LOCALAPPDATA')
        full_path = os.path.join(os.path.dirname(base_local), 'LocalLow', 'DefaultCompany', 'House')
    elif platform.system() == "Darwin":  # macOS
        full_path = os.path.expanduser('~/Library/Application Support/DefaultCompany/House')
    else:
        raise EnvironmentError("Unsupported OS")
    raw_log= os.path.join(full_path, 'water_log.csv')
    df_hist = load_water_data(raw_log)

    # Nur Zeilen vom Spiel-Datum verwenden
    df_today = df_hist[df_hist["Date"] == game_date].copy()
    if df_today.empty:
        print(f" Keine Daten für Spieltag {game_date.date()} im Log.")
        return

    # Feature-Berechnung
    df_today["Day"]       = tomorrow.weekday()
    df_today["DayOfYear"] = tomorrow.dayofyear
    df_today["IsHoliday"] = 0 
    df_today["Util_x_Day"] = df_today["UtilitiesCount"] * df_today["Day"]

    features = ["TriggeredBy", "UtilitiesCount", "Day", "DayOfYear", "Util_x_Day"]
    X_tomorrow = df_today[features]

    #  Vorhersage
    df_today["PredictedUsagem³"] = model.predict(X_tomorrow)
    total = df_today["PredictedUsagem³"].sum()
    print(f"Predicted total usage for {tomorrow.date()}: {total:.3f} m³")

    user_home = os.path.expanduser("~")
    out_path = os.path.join(user_home, "IntelliHome", "Assets", "StreamingAssets", "unity_water_data.csv")
    print(out_path)
    df_out = pd.DataFrame([{
    "Prediction Date": tomorrow.date(),
    "Total Water Usage (m³)": round(total, 2),
    "Estimated Cost (€)": round(total * 2.34, 2)
}])
    os.makedirs(os.path.dirname(out_path), exist_ok=True)
    df_out.to_csv(out_path, index=False)
    print(f" Written to {out_path}")

if __name__ == "__main__":
    if len(sys.argv) > 1:
        predict_tomorrow(sys.argv[1])
    else:
        print(" Bitte Spielzeit (yyyy-mm-dd) von Unity übergeben.")
