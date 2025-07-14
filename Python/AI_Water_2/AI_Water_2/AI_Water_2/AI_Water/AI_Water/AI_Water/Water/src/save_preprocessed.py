# save_preprocessed.py

from preprocess import load_water_data
import os

project_root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
df = load_water_data(os.path.join(project_root, "raw_data", "water_log.csv"))
os.makedirs(os.path.join(project_root, "data"), exist_ok=True)
df.to_csv(os.path.join(project_root, "data", "preprocessed_water_log.csv"), index=False)
print("Preprocessed CSV is written.")