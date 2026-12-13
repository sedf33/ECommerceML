
import os
from pathlib import Path

import joblib
import pandas as pd
import matplotlib.pyplot as plt

from sqlalchemy import create_engine

from sklearn.model_selection import train_test_split
from sklearn.ensemble import RandomForestClassifier
from sklearn.linear_model import LogisticRegression

from sklearn.compose import ColumnTransformer
from sklearn.preprocessing import OneHotEncoder, StandardScaler
from sklearn.pipeline import Pipeline

from sklearn.metrics import (
    accuracy_score,
    precision_score,
    recall_score,
    f1_score,
    confusion_matrix,
    ConfusionMatrixDisplay
)


# 1. PostgreSQL bağlantısı
DATABASE_URL = os.getenv("DATABASE_URL")

if not DATABASE_URL:
    raise ValueError(
        "DATABASE_URL ortam değişkeni tanımlanmamış!"
    )

engine = create_engine(DATABASE_URL)


# 2. Verileri PostgreSQL'den çek
df = pd.read_sql(
    "SELECT * FROM onlineshoppersessions",
    engine
)

print("Veri boyutu:", df.shape)


# 3. Bağımsız ve hedef değişkenler
X = df.drop(columns=["id", "revenue"])
y = df["revenue"]


# 4. Eğitim ve test verilerini ayır
X_train, X_test, y_train, y_test = train_test_split(
    X,
    y,
    test_size=0.20,
    random_state=42,
    stratify=y
)


# 5. Sütunları belirle
categorical_features = ["month", "visitortype"]

numeric_features = [
    col for col in X.columns
    if col not in categorical_features
]


# 6. Random Forest için ön işleme
rf_preprocessor = ColumnTransformer(
    transformers=[
        (
            "cat",
            OneHotEncoder(handle_unknown="ignore"),
            categorical_features
        )
    ],
    remainder="passthrough"
)


# 7. Logistic Regression için ön işleme
lr_preprocessor = ColumnTransformer(
    transformers=[
        (
            "cat",
            OneHotEncoder(handle_unknown="ignore"),
            categorical_features
        ),
        (
            "num",
            StandardScaler(),
            numeric_features
        )
    ]
)


# 8. Modelleri oluştur
models = {
    "RandomForest_v1": Pipeline(steps=[
        ("preprocessor", rf_preprocessor),
        ("classifier", RandomForestClassifier(
            n_estimators=100,
            random_state=42,
            class_weight="balanced"
        ))
    ]),

    "LogisticRegression_v1": Pipeline(steps=[
        ("preprocessor", lr_preprocessor),
        ("classifier", LogisticRegression(
            max_iter=1000,
            class_weight="balanced",
            random_state=42
        ))
    ])
}


# 9. Modelleri eğit, değerlendir ve tahminleri hazırla
all_predictions = []

for model_name, model in models.items():

    print(f"\n========== {model_name} ==========")

    # Model eğitimi
    model.fit(X_train, y_train)

    # Tahmin
    y_pred = model.predict(X_test)
    probabilities = model.predict_proba(X_test)

    true_index = list(model.classes_).index(True)
    purchase_probabilities = probabilities[:, true_index]

    # Performans ölçümleri
    accuracy = accuracy_score(y_test, y_pred)
    precision = precision_score(y_test, y_pred)
    recall = recall_score(y_test, y_pred)
    f1 = f1_score(y_test, y_pred)

    print("Accuracy:", accuracy)
    print("Precision:", precision)
    print("Recall:", recall)
    print("F1 Score:", f1)

    # Tahminleri PostgreSQL'e kaydetmek için hazırla
    predictions_df = pd.DataFrame({
        "sessionid": df.loc[X_test.index, "id"].values,
        "prediction": y_pred,
        "probability": purchase_probabilities,
        "modelname": model_name
    })

    all_predictions.append(predictions_df)

    # Random Forest için karmaşıklık matrisi
    if model_name == "RandomForest_v1":

        cm = confusion_matrix(y_test, y_pred)

        display = ConfusionMatrixDisplay(
            confusion_matrix=cm,
            display_labels=["Satın Almadı", "Satın Aldı"]
        )

        display.plot()
        plt.title("Random Forest - Confusion Matrix")
        plt.show()


# 10. Random Forest modelini kaydet
rf_model = models["RandomForest_v1"]

model_path = (
    Path(__file__).resolve().parent
    / "random_forest_model.joblib"
)

joblib.dump(rf_model, model_path)

print("\nModel kaydedildi:", model_path)


# 11. Random Forest özellik önem dereceleri
feature_names = rf_model.named_steps[
    "preprocessor"
].get_feature_names_out()

importance = rf_model.named_steps[
    "classifier"
].feature_importances_

importance_df = pd.DataFrame({
    "Feature": feature_names,
    "Importance": importance
})

importance_df = importance_df.sort_values(
    by="Importance",
    ascending=False
)

print("\n========== FEATURE IMPORTANCE ==========")
print(importance_df.head(10))


# İlk 10 özelliği görselleştir
plt.figure(figsize=(10, 6))

plt.barh(
    importance_df.head(10)["Feature"][::-1],
    importance_df.head(10)["Importance"][::-1]
)

plt.title("Random Forest - Feature Importance")
plt.xlabel("Importance")
plt.tight_layout()
plt.show()


# 12. İki modelin tahminlerini birleştir
final_predictions = pd.concat(
    all_predictions,
    ignore_index=True
)


# 13. PostgreSQL'e kaydet
final_predictions.to_sql(
    "predictions",
    engine,
    if_exists="append",
    index=False
)

print("\nTahminler PostgreSQL'e kaydedildi!")
print("Toplam yeni tahmin:", len(final_predictions))
print("\nModel karşılaştırması tamamlandı!")


# 14. Veritabanı bağlantısını kapat
engine.dispose()
