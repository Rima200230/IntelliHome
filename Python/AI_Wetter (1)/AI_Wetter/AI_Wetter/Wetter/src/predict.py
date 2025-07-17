import sys
import os
import random
import numpy as np
import pandas as pd
from datetime import datetime, timedelta
import joblib
import warnings
warnings.filterwarnings("ignore", category=UserWarning)

# Pfade setzen, damit src-Module gefunden werden
current_dir = os.path.dirname(os.path.abspath(__file__))
sys.path.append(current_dir)

from train_model import train_and_save_models

# Datum aus Unity übernehmen (Format: yyyy-MM-dd)
if len(sys.argv) > 1:
    try:
        base_date = datetime.strptime(sys.argv[1], "%Y-%m-%d")
        print(f" Spielzeit von Unity erhalten: {base_date}")
    except ValueError:
        print("[WARNUNG] Ungültiges Datumsformat von Unity. Verwende aktuelles Datum.")
        base_date = datetime.now()
else:
    base_date = datetime.now()
    print(" Kein Datum übergeben. Verwende aktuelles Datum.")

# Modellpfad setzen
model_path = os.path.join(current_dir, "..", "models", "weather_models.joblib")
model_path = os.path.abspath(model_path)

# Modelle laden oder neu trainieren
if os.path.exists(model_path):
    models = joblib.load(model_path)
    print(" Modelle geladen.")
else:
    models = train_and_save_models()
    print(" Modelle neu trainiert.")

# Wetterdaten simulieren
today = base_date
tomorrow = today + timedelta(days=1)

today_weather = {
    "date": today.strftime("%Y-%m-%d"),
    "tavg": round(random.uniform(12, 18), 1),
    "tmin": round(random.uniform(7, 12), 1),
    "tmax": round(random.uniform(19, 25), 1),
    "tsun": round(random.uniform(80, 300), 1),
    "snow": 0.0
}

# Rolling Werte
tavg_hist = [today_weather["tavg"] - 1.0, today_weather["tavg"] - 0.5, today_weather["tavg"]]
tsun_hist = [today_weather["tsun"] - 20.0, today_weather["tsun"] - 10.0, today_weather["tsun"]]

tavg_3day_avg = sum(tavg_hist) / len(tavg_hist)
tsun_3day_avg = sum(tsun_hist) / len(tsun_hist)
tsun_7day_avg = sum(tsun_hist * 3) / (len(tsun_hist) * 3)
tsun_7day_std = np.std(tsun_hist * 3, ddof=1)

# Features definieren
feature_sets = {
    'tavg': ['weekday', 'month', 'lag_1_tavg', 'tavg_3day_avg'],
    'tsun': ['weekday', 'month', 'lag_1_tsun', 'lag_2_tsun', 'lag_3_tsun', 'tsun_3day_avg', 'tsun_7day_avg', 'tsun_7day_std'],
    'tmin': ['weekday', 'month', 'lag_1_tavg', 'tavg_3day_avg'],
    'tmax': ['weekday', 'month', 'lag_1_tavg', 'tavg_3day_avg'],
    'snow': ['weekday', 'month', 'lag_1_tavg', 'tavg_3day_avg'],
    'Electricity_Usage_kWh': ['weekday', 'month']
}

feature_inputs = {
    'tavg': {
        'lag_1_tavg': today_weather['tavg'],
        'tavg_3day_avg': tavg_3day_avg,
        'weekday': tomorrow.weekday(),
        'month': tomorrow.month
    },
    'tsun': {
        'weekday': tomorrow.weekday(),
        'month':   tomorrow.month,
        'lag_1_tsun': today_weather['tsun'],
        'lag_2_tsun': tsun_hist[-2],
        'lag_3_tsun': tsun_hist[-3],
        'tsun_3day_avg': tsun_3day_avg,
        'tsun_7day_avg': tsun_7day_avg,
        'tsun_7day_std': tsun_7day_std
    },
    'tmin': {
        'lag_1_tavg': today_weather['tavg'],
        'tavg_3day_avg': tavg_3day_avg,
        'weekday': tomorrow.weekday(),
        'month': tomorrow.month
    },
    'tmax': {
        'lag_1_tavg': today_weather['tavg'],
        'tavg_3day_avg': tavg_3day_avg,
        'weekday': tomorrow.weekday(),
        'month': tomorrow.month
    },
    'snow': {
        'lag_1_tavg': today_weather['tavg'],
        'tavg_3day_avg': tavg_3day_avg,
        'weekday': tomorrow.weekday(),
        'month': tomorrow.month
    },
    'Electricity_Usage_kWh': {
        'weekday': tomorrow.weekday(),
        'month': tomorrow.month
    }
}

# Vorhersagen generieren
prediction = {"date": tomorrow.strftime("%Y-%m-%d")}

for target in models:
    if target not in feature_inputs:
        continue
    X = pd.DataFrame([[feature_inputs[target][col] for col in feature_sets[target]]], columns=feature_sets[target])
    prediction[target] = float(models[target].predict(X)[0])

if "Electricity_Usage_kWh" in prediction:
    prediction["estimated_cost_eur"] = round(prediction["Electricity_Usage_kWh"] * 0.3891, 2)

# Speicherpfad
current_dir = os.path.dirname(os.path.abspath(__file__))

# Gehe so weit zurück, bis "IntelliHome" gefunden wird
while not current_dir.endswith("IntelliHome") and os.path.dirname(current_dir) != current_dir:
    current_dir = os.path.dirname(current_dir)

if not current_dir.endswith("IntelliHome"):
    raise Exception("❌ IntelliHome-Verzeichnis nicht gefunden.")

output_dir = os.path.join(current_dir, "Assets", "StreamingAssets")
os.makedirs(output_dir, exist_ok=True)


# Wetterdaten speichern
weather_df = pd.DataFrame([{
    "Prediction Date": prediction["date"],
    "Average Temperature (°C)": round(prediction.get("tavg", 0.0), 1),
    "Min Temperature (°C)": round(prediction.get("tmin", 0.0), 1),
    "Max Temperature (°C)": round(prediction.get("tmax", 0.0), 1),
    ##"Sunshine Hours": round(prediction.get("tsun", 0.0), 1),
    "Snowfall (cm)": round(prediction.get("snow", 0.0), 1)
}])
weather_df.to_csv(os.path.join(output_dir, "unity_weather_data.csv"), index=False, encoding="utf-8-sig")

# Stromdaten speichern
electricity_df = pd.DataFrame([{
    "Prediction Date": prediction["date"],
    "Electricity Usage (kWh)": round(prediction.get("Electricity_Usage_kWh", 0.0), 2),
    "Estimated Cost (€)": round(prediction.get("estimated_cost_eur", 0.0), 2)
}])

electricity_df.to_csv(os.path.join(output_dir, "electricity_prediction.csv"), index=False, encoding="utf-8-sig")

print("Vorhersagen gespeichert.")
