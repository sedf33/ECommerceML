# ECommerceML – E-Commerce Purchase Intention Prediction System

PostgreSQL tabanlı, makine öğrenmesi destekli e-ticaret müşteri satın alma eğilimi tahmin sistemi.

## Proje Hakkında

ECommerceML, e-ticaret sitelerindeki müşteri oturum verilerini analiz ederek müşterilerin bir oturum sonunda satın alma gerçekleştirip gerçekleştirmeyeceğini tahmin etmeyi amaçlayan bir veri tabanı ve makine öğrenmesi projesidir.

Sistem, PostgreSQL üzerinde saklanan verileri Python ile işler, eğitilmiş makine öğrenmesi modelini FastAPI aracılığıyla sunar ve ASP.NET Core Web API üzerinden tahmin işlemlerini gerçekleştirir.

## Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| PostgreSQL 18 | İlişkisel veritabanı |
| Python 3.14 | Veri işleme ve model eğitimi |
| Pandas | Veri analizi |
| Scikit-learn | Makine öğrenmesi |
| Random Forest | Ana tahmin modeli |
| Logistic Regression | Karşılaştırma modeli |
| FastAPI | Python tahmin servisi |
| ASP.NET Core Web API (.NET 10) | Backend API |
| Entity Framework Core | Veritabanı işlemleri |
| SQLAlchemy | Python-Veritabanı bağlantısı |
| Joblib | Eğitilmiş modelin kaydedilmesi |

## Veri Seti

Projede Kaggle üzerinde yayımlanan **Online Shoppers Purchasing Intention Dataset** kullanılmıştır.

- Toplam kayıt: 12.330
- Toplam sütun: 19
- Hedef değişken: `Revenue`
- Tahmin hedefi: Müşterinin satın alma gerçekleştirip gerçekleştirmeyeceği.

## Makine Öğrenmesi Modelleri

Projede iki sınıflandırma algoritması karşılaştırılmıştır:

- Random Forest
- Logistic Regression

### Model Performansları

| Metrik | Random Forest | Logistic Regression |
|---|---:|---:|
| Accuracy | 88.56% | 85.04% |
| Precision | 61.63% | 51.16% |
| Recall | 69.37% | 74.87% |
| F1-Score | 65.27% | 60.79% |

Random Forest, daha yüksek F1-Score değeri nedeniyle tahmin servisinde kullanılacak ana model olarak seçilmiştir.

Eğitilmiş model `random_forest_model.joblib` dosyasında saklanmaktadır.

## Sistem Mimarisi

Sistem üç temel bileşenden oluşmaktadır:

1. **PostgreSQL:** Müşteri oturum verileri ve tahmin sonuçları saklanır.
2. **ASP.NET Core Web API:** İstemciden gelen istekleri yönetir, veritabanından oturum bilgilerini alır ve tahmin servisiyle iletişim kurar.
3. **Python FastAPI:** Eğitilmiş Random Forest modelini yükler ve satın alma tahmini üretir.

### Tahmin İş Akışı

1. İstemci Swagger arayüzü üzerinden tahmin isteği gönderir.
2. ASP.NET Core API, ilgili oturum verisini PostgreSQL'den alır.
3. Oturum verileri HTTP/JSON aracılığıyla Python FastAPI servisine gönderilir.
4. Random Forest modeli satın alma tahmini üretir.
5. Tahmin sonucu ASP.NET Core API'ye döndürülür.
6. Tahmin sonucu PostgreSQL veritabanındaki `predictions` tablosuna kaydedilir.

## API Endpointleri

ASP.NET Core Web API:

| HTTP | Endpoint | Açıklama |
|---|---|---|
| GET | `/api/Sessions` | Oturumları listeler |
| GET | `/api/Sessions/{id}` | Belirli oturumu getirir |
| POST | `/api/Prediction/predict/{sessionId}` | Oturum için tahmin üretir |
| GET | `/api/PredictionHistory` | Tahmin geçmişini listeler |
| GET | `/api/PredictionHistory/session/{sessionId}` | Oturuma ait tahmin geçmişini getirir |
| GET | `/api/Model/metrics` | Model performans metriklerini getirir |

## Kurulum ve Çalıştırma

### Gereksinimler

- PostgreSQL 18
- Python 3.14
- .NET 10 SDK

### 1. Repository'yi klonlayın

```bash
git clone https://github.com/sedf33/ECommerceML.git
cd ECommerceML
```

### 2. Python ortamını hazırlayın

```powershell
python -m venv venv
.\venv\Scripts\Activate.ps1
pip install -r requirements.txt
```

### 3. Veritabanını hazırlayın

PostgreSQL üzerinde `ECommerceML` isimli veritabanını oluşturun ve Kaggle veri setini `onlineshoppersessions` tablosuna aktarın.

Python bağlantısı için PowerShell ortam değişkenini tanımlayın:

```powershell
$env:DATABASE_URL = "postgresql+psycopg2://postgres:<PASSWORD>@localhost:5432/ECommerceML"
```

`<PASSWORD>` kısmını kendi PostgreSQL parolanızla değiştirin. Gerçek parolanızı GitHub'a veya kaynak kodlarına eklemeyin.

### 4. Makine öğrenmesi modelini eğitin

```powershell
python main.py
```

Bu işlem modelleri eğitir, performanslarını değerlendirir, Random Forest modelini kaydeder ve test tahminlerini veritabanına ekler.

### 5. Python FastAPI servisini başlatın

```powershell
python -m uvicorn predict_api:app --reload --host 127.0.0.1 --port 8000
```

FastAPI Swagger arayüzü:

`http://127.0.0.1:8000/docs`

### 6. ASP.NET Core API'yi başlatın

Yeni bir PowerShell penceresi açın:

```powershell
cd ECommerce