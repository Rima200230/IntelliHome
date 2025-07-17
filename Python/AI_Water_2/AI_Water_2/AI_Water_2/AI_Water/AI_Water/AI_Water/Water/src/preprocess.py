import pandas as pd
import os
from sklearn.preprocessing import LabelEncoder

current_dir = os.path.dirname(os.path.abspath(__file__))
project_root = os.path.dirname(current_dir)

# List of holidays for the IsHoliday feature (extend with actual dates)
holiday_list = [
    pd.Timestamp('2025-01-01'),  # New Year's Day (nationwide)
    pd.Timestamp('2025-01-06'),  # Epiphany (BW, BY, ST)
    pd.Timestamp('2025-03-21'),  # Good Friday 2025 (nationwide, movable)
    pd.Timestamp('2025-04-21'),  # Easter Monday 2025 (nationwide, movable)
    pd.Timestamp('2025-05-01'),  # Labour Day (nationwide)
    pd.Timestamp('2025-05-29'),  # Ascension Day 2025 (nationwide, movable)
    pd.Timestamp('2025-06-09'),  # Whit Monday 2025 (nationwide, movable)
    pd.Timestamp('2025-06-19'),  # Corpus Christi (BW, BY, HE, NW, RP, SL, parts of SN, TH; movable)
    pd.Timestamp('2025-08-08'),  # Augsburg Peace Festival (only Augsburg)
    pd.Timestamp('2025-08-15'),  # Assumption Day (SL, parts of BY)
    pd.Timestamp('2025-10-03'),  # German Unity Day (nationwide)
    pd.Timestamp('2025-10-31'),  # Reformation Day (BB, MV, SN, ST, SH, HB, HH, NI)
    pd.Timestamp('2025-11-01'),  # All Saints' Day (BW, BY, NW, RP, SL)
    pd.Timestamp('2025-12-25'),  # Christmas Day (nationwide)
    pd.Timestamp('2025-12-26'),  # Boxing Day (nationwide)
    pd.Timestamp('2025-11-19'),  # Day of Repentance and Prayer 2025 (only SN, movable)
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