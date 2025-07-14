# src/check_csv_format.py
import os

# Datei-Pfad zur Rohdatei
csv_path = os.path.join("..", "raw_data", "export.csv")

# Zeilen durchgehen und auf Spaltenanzahl prüfen
with open(csv_path, "r", encoding="utf-8") as f:
    for i, line in enumerate(f):
        num_commas = line.count(",")
        if num_commas != 4:  # Erwartet werden 5 Spalten → 4 Kommata
            print(f" Zeile {i+1} hat {num_commas + 1} Spalten: {line.strip()}")
