Smart City Live Dashboard - v8.0 Final

This project is a real-time smart city management simulation built on a modern, multi-layered asynchronous architecture. It leverages `C# ASP.NET Core API` on the backend, `Dapper (SQL)` for high-performance data operations, `SignalR WebSockets` for real-time broadcasting, and `Leaflet.js` as the interactive map engine.

## 🚀 Key Features & Architecture
* **Layered Architecture:** Clear separation of concerns across Controllers, Services, and Data layers.
* **High-Performance Data Access:** Utilizing **Dapper ORM** for lightweight, blazing-fast SQLite database queries.
* **Thread Synchronization (Concurrency Management):** Implements `SemaphoreSlim` on the backend to safely resolve race conditions when multiple vehicles request the final parking spot simultaneously.
* **Real-Time Navigation Engine:** Instead of teleporting across coordinates, vehicles traverse streets gracefully like real GPS devices using custom step-by-step coordinate interpolation.
* **Fault-Tolerant Icon Layer:** Powered by standard browser-friendly HTML DivIcon (Emoji) layouts, ensuring the dashboard never suffers from broken external image URLs or blank maps.

## ⚙️ Interactive Live Scenarios
1. **🏁 Parking Space Race (Truck vs. Police Car):** Two distinct vehicles set off from different routes using slow, real-time turn-by-turn navigation to occupy the last remaining spot at the ISPARK parking lot. The backend semaphore grants access to only one winner, leaving the other outside.
2. **🔥 Emergency Fire Alarm:** Triggering the fire alarm spawns a Fire Engine (`🚒`) instantly. The UI dynamically shifts into "Emergency Corridor Mode," drawing a priority route as the fire truck navigates to the incident scene.
3. **🚨 Smart Container Tampering / Theft Notification:** Simulating container theft pushes a real-time alert via SignalR. The container's location updates instantly on the map, pivoting the system into "Security Search Mode."


Akıllı Şehir Canlı Yönetim Paneli (Smart City Live Dashboard) - v8.0 Final

Bu proje; modern, çok katmanlı ve asenkron bir mimari kullanılarak geliştirilmiş, gerçek zamanlı bir akıllı şehir yönetim simülasyonudur. Arka planda `C# ASP.NET Core API`, veri katmanında `Dapper (SQL)`, anlık sinyalizasyonda `SignalR WebSockets` ve ön yüzde `Leaflet.js` harita motoru entegrasyonu barındırır.

## 🚀 Proje Öne Çıkanları & Mimari
* **Katmanlı Mimari (Layered Architecture):** Controller, Servis ve Veri katmanları birbirinden tamamen soyutlanmıştır.
* **Yüksek Performanslı Veri Yönetimi:** Veritabanı sorguları hafif ve son derece hızlı olan **Dapper ORM** ile yönetilmektedir.
* **Eşzamanlılık ve Kilit Yönetimi (Thread Synchronization):** Otopark yer kapma yarışında, aynı milisaniyede gelen istekleri güvenli bir şekilde işlemek için `SemaphoreSlim` yapısı kullanılmıştır.
* **Canlı Navigasyon Motoru (Turn-by-Turn Navigation):** Araçlar harita üzerinde aniden zıplamak yerine, koordinat interpolasyonu sayesinde gerçek birer GPS cihazı gibi caddeleri ağır ağır ve tane tane takip eder.
* **Güvenli İkon Katmanı:** İnternet kesintilerinden ve dış kaynaklı URL çökmelerinden etkilenmeyen, tarayıcı dostu HTML DivIcon (Emoji) tabanlı görsel motor mimarisi.

## ⚙️ Canlı Test Senaryoları
1. **🏁 Otopark Rezervasyon Yarışı (Kamyon vs Polis Otosu):** İki araç farklı caddelerden yola çıkarak İSPARK otoparkındaki son boş yeri kapmak için gerçek zamanlı navigasyonla ilerler. Arka plandaki semaphore kilidi sayesinde sadece bir araç otoparkı girer, diğeri ise dışarıda kalır.
2. **🔥 Acil Durum Yangın Alarmı:** Yangın ihbarı tetiklendiği an haritada bir İtfaiye Aracı (`🚒`) belirir. Harita rotası acil geçiş koridoruna dönüşür ve itfaiye olay yerine intikal eder.
3. **🚨 Akıllı Konteyner Sabotaj / Çalma Bildirimi:** Konteyner hırsızlığı simüle edildiğinde, SignalR vasıtasıyla ön yüze anlık uyarı düşer. Konteynerın konumu haritada güncellenir ve sistem "Asayiş Arama Modu"na geçer.
