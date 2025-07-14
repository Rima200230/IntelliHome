# weather_api.py
from flask import Flask, jsonify
from src.predict import get_weather_for_unity_json

app = Flask(__name__)

@app.route("/predict-weather", methods=["GET"])
def predict_weather():
    try:
        prediction = get_weather_for_unity_json()  # This returns the prediction dict
        return jsonify(prediction)
    except Exception as e:
        return jsonify({"error": str(e)}), 500

if __name__ == "__main__":
    app.run(host="localhost", port=5005)
