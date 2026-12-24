# مرحله ۹۵ — ممیزی سازگاری APIهای Unity

تاریخ: 2026-12-24  
نسخه ثبت‌شده پروژه: Unity 6000.7.0f1  
شاخه: main  
وضعیت: بررسی ایستا و اصلاح API منسوخ؛ بدون اجرای Unity Editor یا کامپایل

## خلاصه نتیجه

در بررسی APIهای مورد استفاده در اسکریپت‌های پروژه، یک مورد مشخص منسوخ‌شدن پیدا شد: `FindFirstObjectByType<T>()`. مستندات رسمی Unity برای شاخه 6000.7 اعلام می‌کند این متد منسوخ است و برای جست‌وجوی هر نمونه فعال از `FindAnyObjectByType<T>()` استفاده شود.

در ۱۳ فایل، مجموعاً ۱۸ فراخوانی از `FindFirstObjectByType<T>()` به `FindAnyObjectByType<T>()` تغییر یافت. هر فایل پس از تغییر دوباره از GitHub خوانده شد و محتوای آن با نسخه ارسال‌شده تطبیق داده شد. بررسی نهایی همان فایل‌ها نشان داد عبارت قدیمی در آن‌ها باقی نمانده است.

## فایل‌های اصلاح‌شده

1. `Assets/Game/Scripts/UI/QuestJournalController.cs`
2. `Assets/Game/Scripts/Enemies/BossEncounterPersistence.cs`
3. `Assets/Game/Scripts/Player/AriaDeathRespawnController.cs`
4. `Assets/Game/Scripts/Abilities/CrystalEnergyPickup.cs`
5. `Assets/Game/Scripts/Abilities/ResonanceGate.cs`
6. `Assets/Game/Scripts/Abilities/WorldDoorInteractable.cs`
7. `Assets/Game/Scripts/Enemies/EnemyWorldPersistence.cs`
8. `Assets/Game/Scripts/Level/LevelFlowController.cs`
9. `Assets/Game/Scripts/Save/CheckpointBeacon.cs`
10. `Assets/Game/Scripts/UI/InteractionPromptHUD.cs`
11. `Assets/Game/Scripts/UI/LevelObjectiveHUD.cs`
12. `Assets/Game/Scripts/UI/QuestObjectiveMarkerController.cs`
13. `Assets/Game/Scripts/Level/LevelFlowZone.cs`

## بررسی APIهای دیگر

- `Component.GetComponentsInParent<T>(bool, List<T>)`: امضای فهرست‌محور در مستندات رسمی 6000.7 وجود دارد؛ استفاده پروژه با این امضا هم‌خوان است.
- `Physics.OverlapSphereNonAlloc`: در مستندات رسمی 6000.7 موجود است. این متد تعداد برخوردهای نوشته‌شده در بافر را برمی‌گرداند و اگر بافر پر شود بزرگ‌تر نمی‌شود؛ اندازه بافر و هشدار پرشدن آن باید در تست صحنه بررسی شود.
- `Physics.RaycastNonAlloc`: در مستندات رسمی 6000.7 موجود است.
- `WaitForSecondsRealtime` و `MaterialPropertyBlock`: در کد استفاده شده‌اند؛ در این بررسی نشانه‌ای از ناسازگاری کامپایل پیدا نشد، اما رفتار واقعی و کارایی آن‌ها در صحنه آزمایش نشده است.
- استفاده از `UnityEditor` در دو ابزار داخل `Assets/Editor` قرار دارد؛ این محل‌گذاری با جداسازی کدهای Editor از کدهای Runtime هم‌خوان است.
- اسکریپت‌های رابط کاربری از `UnityEngine.UI` استفاده می‌کنند، اما `Packages/manifest.json` همچنان وابستگی خالی دارد. بنابراین وجود و Resolve شدن بسته uGUI هنوز مانع بازشدن و کامپایل معنادار پروژه است و باید پیش از اولین Compile Gate در Package Manager تأیید شود.

## نکته رفتاری مهم درباره FindAnyObjectByType

`FindAnyObjectByType` تضمین نمی‌کند هر بار همان نمونه را برگرداند؛ فقط یک نمونه فعال از نوع خواسته‌شده را پیدا می‌کند. این جایگزینی برای مسیرهای خودکارِ پیدا کردن سرویس‌ها و اجزایی انجام شد که معماری فعلی انتظار دارد از هرکدام فقط یک نمونه فعال وجود داشته باشد.

در صحنه واقعی باید یکتایی سرویس‌هایی مانند `LocalSaveService` و اجزای بازیکن بررسی شود. اگر چند نمونه از یک نوع وجود داشته باشد، ارجاع صریح از Inspector یا الگوی Singleton معتبرتر از جست‌وجوی عمومی است.

## محدودیت‌ها و موارد باز

- هیچ‌یک از فایل‌ها در Unity Editor وارد یا کامپایل نشدند.
- هیچ تست Play Mode، ساخت APK، تست دستگاه Android یا تست صحنه انجام نشد.
- این ممیزی جایگزین کامپایلر C# نیست و تضمین نمی‌کند همه خطاهای احتمالی API، نوع‌ها، اسمبلی‌ها یا وابستگی‌ها کشف شده‌اند.
- uGUI هنوز در manifest ثبت یا در Package Manager تأیید نشده است.
- پروژه هنوز Scene، Prefab و Assetهای واقعی ثبت‌شده ندارد؛ اتصال ارجاع‌ها و تست رفتار همچنان به مرحله Unity Editor نیاز دارد.
- نسخه پروژه روی 6000.7.0f1 باقی ماند؛ ارتقا به patch جدیدتر بدون بررسی جداگانه و تصمیم آگاهانه انجام نشد.

## نتیجه

یک ناسازگاری قطعی از نوع API منسوخ شناسایی و در ۱۳ فایل اصلاح شد. سه API مهم دیگر در مستندات 6000.7 با امضای استفاده‌شده هم‌خوانی دارند. با این حال، وضعیت پروژه همچنان «آماده برای اولین ورود به Unity پس از حل uGUI» است، نه «کامپایل‌شده» یا «قابل‌بازی».
