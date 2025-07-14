import pandas as pd
import numpy as np
import joblib
import os
import sys

from sklearn.ensemble import RandomForestRegressor
from sklearn.metrics import mean_absolute_error, mean_squared_error
from sklearn.model_selection import GridSearchCV, TimeSeriesSplit
from sklearn.preprocessing import LabelEncoder

# Pfad-Setup
dir_current  = os.path.dirname(os.path.abspath(__file__))
project_root = os.path.dirname(dir_current)
sys.path.append(os.path.join(project_root, "src"))

from preprocess import load_water_data


def train_models():
    # Load & preprocess data
    data_path = os.path.join(project_root, "raw_data", "water_log.csv")
    df = load_water_data(data_path)

    # Additional time-based features
    df['Month']     = df['Date'].dt.month
    df['DayOfYear'] = df['Date'].dt.dayofyear
    holiday_list = [] # insert actual holidays here
    df['IsHoliday'] = df['Date'].isin(holiday_list).astype(int)

    # Interaction feature
    df['Util_x_Day'] = df['UtilitiesCount'] * df['Day']

    features = [
        'TriggeredBy',
        'UtilitiesCount',
        'Day',
        'DayOfYear',
        'Util_x_Day'
    ]
    target = 'VolumeUsedL'

    X = df[features]
    y = df[target]

    # Chronological split: 80% Training, 20% Test
    split_idx = int(len(df) * 0.8)
    train_X, test_X = X.iloc[:split_idx], X.iloc[split_idx:]
    train_y, test_y = y.iloc[:split_idx], y.iloc[split_idx:]

    # Hyperparameter-Grid
    param_grid = {
        'n_estimators':     [100, 200],
        'max_depth':        [5, 10],
        'min_samples_leaf': [5, 10]
    }

    tscv = TimeSeriesSplit(n_splits=5)
    grid = GridSearchCV(
        RandomForestRegressor(random_state=42),
        param_grid=param_grid,
        scoring='neg_mean_absolute_error',
        cv=tscv,
        n_jobs=-1
    )
    grid.fit(train_X, train_y)
    model = grid.best_estimator_

    print(f" Best CV MAE = {-grid.best_score_:.3f}, params = {grid.best_params_}")

    # Feature-Importances
    print(" Feature importances:")
    for name, imp in zip(features, model.feature_importances_):
        print(f"   • {name:15s}: {imp:.3f}")

    # Trainings-Performance
    tr_pred   = model.predict(train_X)
    tr_mae    = mean_absolute_error(train_y, tr_pred)
    tr_rmse   = np.sqrt(mean_squared_error(train_y, tr_pred))
    print(f" Train  MAE: {tr_mae:.3f}, RMSE: {tr_rmse:.3f}")

    # Check OOB-Score 
    rf_oob = RandomForestRegressor(
        n_estimators=model.n_estimators,
        max_depth=model.max_depth,
        min_samples_leaf=model.min_samples_leaf,
        oob_score=True,
        random_state=42
    )
    rf_oob.fit(train_X, train_y)
    print(f" OOB R² score: {rf_oob.oob_score_:.3f}")

    # Test-Performance
    te_pred = model.predict(test_X)
    te_mae  = mean_absolute_error(test_y, te_pred)
    te_rmse = np.sqrt(mean_squared_error(test_y, te_pred))
    print(f" Test   MAE: {te_mae:.3f}, RMSE: {te_rmse:.3f}")

    return model


def save_models():
    model     = train_models()
    model_dir = os.path.join(project_root, "models")
    os.makedirs(model_dir, exist_ok=True)
    path = os.path.join(model_dir, "water_models.joblib")
    joblib.dump(model, path)
    print(f" Model saved: {path}")
    return model


if __name__ == "__main__":
    save_models()
