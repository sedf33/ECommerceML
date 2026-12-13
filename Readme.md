
# ECommerceML
## PostgreSQL Tabanlı E-Ticaret Müşteri Satın Alma Tahmin Sistemi

### Proje Hakkında
Bu proje, e-ticaret sitelerindeki müşteri oturum verilerini analiz ederek müşterilerin satın alma gerçekleştirip gerçekleştirmeyeceğini tahmin etmeyi amaçlamaktadır.

### Kullanılan Teknolojiler
- PostgreSQL
- Python
- Pandas
- Scikit-learn
- Random Forest
- Logistic Regression
- FastAPI
- ASP.NET Core Web API
- Entity Framework Core

### Veri Seti
Kaggle Online Shoppers Purchasing Intention Dataset kullanılmıştır.

- Toplam kayıt: 12.330
- Hedef değişken: Revenue
- Tahmin hedefi: Müşterinin satın alma yapıp yapmayacağı

### Makine Öğrenmesi
Projede Random Forest ve Logistic Regression algoritmaları değerlendirilmiştir.

Random Forest sonuçları:
- Accuracy: 88.56%
- Precision: 61.63%
- Recall: 69.37%
- F1-Score: 65.27%

### Sistem Mimarisi
1. Veriler PostgreSQL veritabanında saklanır.
2. ASP.NET Core Web API oturum verisini alır.
3. Veriler Python FastAPI servisine gönderilir.
4. Eğitilmiş makine öğrenmesi modeli tahmin üretir.
5. Tahmin sonucu PostgreSQL veritabanına kaydedilir.

### Projenin Amacı
Makine öğrenmesi kullanarak e-ticaret müşteri davranışlarını analiz etmek ve satın alma olasılığını tahmin etmektir.
