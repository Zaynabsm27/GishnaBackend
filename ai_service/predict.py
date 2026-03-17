from flask import Flask, request, jsonify
import joblib

app = Flask(__name__)

model = joblib.load("financial_model.pkl")
encoder = joblib.load("label_encoder.pkl")

@app.route("/predict", methods=["POST"])
def predict():
    data = request.json

    income = data["income"]
    spending = data["spending"]
    savings = data["savings"]

    prediction = model.predict([[income, spending, savings]])
    risk = encoder.inverse_transform(prediction)

    return jsonify({"predicted_risk": risk[0]})

if __name__ == "__main__":
    app.run(port=5000)
