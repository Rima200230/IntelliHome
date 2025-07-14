
import pandas as pd
import numpy as np
import joblib
import os
import sys

from sklearn.ensemble import RandomForestRegressor
from sklearn.metrics import mean_absolute_error, mean_squared_error
from sklearn.model_selection import GridSearchCV, TimeSeriesSplit
from sklearn.model_selection import train_test_split

# Dynamischer Importpfad
current_dir = os.path.dirname(os.path.abspath(__file__))
project_root = os.path.dirname(current_dir)
sys.path.append(os.path.join(project_root, "src"))

from preprocess import load_weather_data

def load_power_consumption(log_path):
    try:
        df = pd.read_csv(os.path.join(log_path, "electricity_log.csv"), sep=None, engine="python")
        df["GameStartTime"] = pd.to_datetime(df["GameStartTime"], errors="coerce", dayfirst=True)
        df["date"] = df["GameStartTime"].dt.date
        df_grouped = df.groupby("date")["ConsumedPowerWh"].sum().reset_index()
        df_grouped["Electricity_Usage_kWh"] = df_grouped["ConsumedPowerWh"] / 1000
        df_grouped["date"] = pd.to_datetime(df_grouped["date"])
        df_grouped["weekday"] = df_grouped["date"].dt.weekday
        df_grouped["month"] = df_grouped["date"].dt.month
        return df_grouped[["weekday", "month", "Electricity_Usage_kWh"]]
    except Exception as e:
        print("[WARNUNG] Stromdaten konnten nicht geladen werden:", e)
        return pd.DataFrame()

def train_models():
    data_path = os.path.join(project_root, "data", "editedExport.csv")
    df = load_weather_data(data_path)

    base_features = ['weekday', 'month']
    feature_sets = {
        'tavg': base_features + ['lag_1_tavg', 'tavg_3day_avg'],
        'tsun': base_features + ['lag_1_tsun','lag_2_tsun','lag_3_tsun', 'tsun_3day_avg','tsun_7day_avg','tsun_7day_std'],
        'tmin': base_features + ['lag_1_tavg', 'tavg_3day_avg'],
        'tmax': base_features + ['lag_1_tavg', 'tavg_3day_avg'],
        'snow': base_features + ['lag_1_tavg', 'tavg_3day_avg'],
    }
    targets = list(feature_sets.keys())

    # ➕ Stromverbrauchsmodell ergänzen
    electricity_path = os.path.join("C:\\Users\\yazan\\AppData\\LocalLow\\DefaultCompany\\House")  # dein Unity-Pfad
    df_power = load_power_consumption(electricity_path)
    if not df_power.empty:
        feature_sets["Electricity_Usage_kWh"] = ['weekday', 'month']
        targets.append("Electricity_Usage_kWh")

    param_grid = {
        'n_estimators': [50, 100, 200],
        'max_depth': [None, 5, 10],
        'min_samples_leaf': [1, 2, 5],
    }

    tscv = TimeSeriesSplit(n_splits=5)
    models = {}
    results = {}

    for target in targets:
        if target in df.columns:
            X = df[feature_sets[target]].copy()
            y = df[target]
        elif target == "Electricity_Usage_kWh" and not df_power.empty:
            X = df_power[feature_sets[target]]
            y = df_power[target]
        else:
            continue

        X_train, X_test, y_train, y_test = train_test_split(X, y, test_size=0.2, shuffle=False)

        if target == 'tsun':
            grid = GridSearchCV(
                estimator=RandomForestRegressor(random_state=42),
                param_grid=param_grid,
                scoring='neg_mean_absolute_error',
                cv=tscv,
                n_jobs=-1
            )
            grid.fit(X_train, y_train)
            model = grid.best_estimator_
            print(f"tsun: best CV-MAE = {(-grid.best_score_):.2f}, params = {grid.best_params_}")
        else:
            model = RandomForestRegressor(random_state=42)
            model.fit(X_train, y_train)

        y_pred = model.predict(X_test)
        mae = mean_absolute_error(y_test, y_pred)
        rmse = np.sqrt(mean_squared_error(y_test, y_pred))

        models[target] = model
        results[target] = {'MAE': mae, 'RMSE': rmse}
        print(f"\nZiel: {target}")
        print(f" MAE: {mae:.2f}")
        print(f" RMSE: {rmse:.2f}")

    return models, results

def train_and_save_models():
    model_dir = os.path.join(project_root, "models")
    os.makedirs(model_dir, exist_ok=True)
    model_path = os.path.join(model_dir, "weather_models.joblib")

    models, results = train_models()
    joblib.dump(models, model_path)

    print(f"\nModelle erfolgreich gespeichert nach: {model_path}")
    print("\nTrainings-Ergebnisse:")
    for target, metrics in results.items():
        print(f"{target}: MAE = {metrics['MAE']:.2f}, RMSE = {metrics['RMSE']:.2f}")
    return models

if __name__ == "__main__":
    train_and_save_models()
