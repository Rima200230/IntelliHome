import pandas as pd
import numpy as np

def load_weather_data(filepath):
    df = pd.read_csv(filepath, sep=',')  #für generate_editedExport.py nutze ; /fur train_model.py nutze , 
    df.columns = df.columns.str.strip()
     
    
# Alle Kommas in Punkten umwandeln und in float casten
    for col in ['tavg', 'tmin', 'tmax', 'snow', 'tsun']:
     df[col] = df[col].astype(str).str.replace(',', '.').astype(float)
    
    if 'date' in df.columns:
        df['date'] = pd.to_datetime(df['date'], dayfirst=True, errors='coerce') # gibt manschmal Fehler, wenn das Datum nicht im richtigen Format ist  
        df = df.sort_values('date')
    # Nur leere Datums- oder Originalwerte dropen
    df = df.dropna(subset=['date','tavg','tsun'])



    df['weekday'] = df['date'].dt.weekday # Montag=0, Sonntag=6
    df['month'] = df['date'].dt.month # Januar=1, Dezember=12

    df['lag_1_tavg'] = df['tavg'].shift(1) # Vorheriger Tag
    df['tavg_3day_avg'] = df['tavg'].rolling(window=3).mean() # 3-Tage-Durchschnitt
    
    df['lag_1_tsun'] = df['tsun'].shift(1)
    df['lag_2_tsun']    = df['tsun'].shift(2)
    df['lag_3_tsun']    = df['tsun'].shift(3)
    df['tsun_3day_avg']  = df['tsun'].rolling(window=3).mean()
    df['tsun_7day_avg']  = df['tsun'].rolling(window=7).mean()
    df['tsun_7day_std']  = df['tsun'].rolling(window=7).std() #

    

    df = df.dropna() # Entfernt alle Zeilen mit NaN-Werten, die durch Verschiebungen und Rollings entstanden sind

    return df