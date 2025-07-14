import pandas as pd
import os
from sklearn.preprocessing import LabelEncoder

current_dir = os.path.dirname(os.path.abspath(__file__))
project_root = os.path.dirname(current_dir)

# List of holidays for the IsHoliday feature (extend with actual dates)
holiday_list = [
    pd.Timestamp('2025-01-01'),  # Example: New Year's Day
]

# Load and preprocess water usage data
def load_water_data(filepath):
    # Read raw CSV data
    df = pd.read_csv(filepath, sep=',')
    df.columns = df.columns.str.strip()

    # Parse timestamp and extract date
    df['StartTime'] = pd.to_datetime(df['GameStartTime'], errors='coerce', dayfirst=True)
    df['Date'] = df['StartTime'].dt.floor('D')

    # Aggregate daily usage per user
    daily = df.groupby(['TriggeredBy', 'Date']).agg(
        VolumeUsedL=('VolumeUsedL', 'sum'),
        UtilitiesCount=('FixtureType', 'nunique')
    ).reset_index()

    # Feature engineering: time-based features
    daily['Month']     = daily['Date'].dt.month
    daily['Day']       = daily['Date'].dt.weekday
    daily['DayOfYear'] = daily['Date'].dt.dayofyear
    daily['IsHoliday'] = daily['Date'].isin(holiday_list).astype(int)

    # Interaction feature
    daily['Util_x_Day'] = daily['UtilitiesCount'] * daily['Day']

    # Convert Volume to cubic meters
    daily['VolumeUsedL'] = daily['VolumeUsedL'] / 1000

    # Encode 'TriggeredBy' as numeric
    le = LabelEncoder()
    daily['TriggeredBy'] = le.fit_transform(daily['TriggeredBy'].astype(str))

    return daily