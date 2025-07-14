from preprocess import load_weather_data
#Dieses File macht eine Zusammenfassung der Wetterdaten wobei sie berechnet Monatsstatistiken
# Lade und verarbeite Wetterdaten
df = load_weather_data("rawdata/export.csv")

# Gruppiere nach Monat
monthly_stats = df.groupby("month").agg({
    "tavg": ["mean", "std"],
    "tmin": ["mean"],
    "tmax": ["mean"],
    "tsun": ["mean", "std"],
    "snow": ["mean", "std"]
}).reset_index()

# Spaltennamen anpassen
monthly_stats.columns = [
    'month', 'tavg_mean', 'tavg_std', 'tmin_mean', 'tmax_mean',
    'tsun_mean', 'tsun_std', 'snow_mean', 'snow_std'
]

# Speichern als CSV
monthly_stats.to_csv("data/monthly_weather_patterns.csv", index=False)

print(" Monatsstatistik gespeichert unter: data/monthly_weather_patterns.csv")
