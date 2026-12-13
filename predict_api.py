
from pathlib import Path

import joblib
import pandas as pd

from fastapi import FastAPI
from pydantic import BaseModel

model_path = Path(__file__).resolve().parent / "random_forest_model.joblib"
model = joblib.load(model_path)

app = FastAPI(title="ECommerceML Prediction API")


class SessionData(BaseModel):
    administrative: int
    administrativeduration: float
    informational: int
    informationalduration: float
    productrelated: int
    productrelatedduration: float
    bouncerates: float
    exitrates: float
    pagevalues: float
    specialday: float
    month: str
    operatingsystems: int
    browser: int
    region: int
    traffictype: int
    visitortype: str
    weekend: bool


@app.get("/")
def home():
    return {"message": "ECommerceML Prediction API is running"}


@app.post("/predict")
def predict(data: SessionData):
    input_data = pd.DataFrame([data.model_dump()])

    prediction = bool(model.predict(input_data)[0])

    probabilities = model.predict_proba(input_data)[0]
    true_index = list(model.classes_).index(True)

    purchase_probability = float(probabilities[true_index])

    return {
        "prediction": prediction,
        "result": "Satın Alacak" if prediction else "Satın Almayacak",
        "purchase_probability": round(purchase_probability, 4)
    }
