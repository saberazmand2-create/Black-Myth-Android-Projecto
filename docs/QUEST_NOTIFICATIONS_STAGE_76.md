# گزارش مرحله ۷۶ — اعلان‌های مأموریت

وضعیت: پیاده‌سازی کد و مستندات در شاخه `main` ثبت شده است. ساخت UI در صحنه و تست Unity/Android انجام نشده است.

## هدف
نمایش اعلان‌های کوتاه و غیرمزاحم هنگام تغییر هدف یا وضعیت مأموریت، بدون قفل‌کردن کنترل‌های بازی و بدون تکرار اعلان هنگام بارگذاری Save.

## تغییرات

### LevelFlowController.cs
- رویداد جدید `StateRestored` اضافه شد.
- هنگام بازیابی وضعیت از Save، ابتدا `StateRestored` و سپس `StateChanged` منتشر می‌شود.
- این ترتیب به رابط‌های گذرا اجازه می‌دهد قبل از دریافت رویداد عمومی، وضعیت ذخیره‌شده را بی‌صدا همگام کنند.
- مسیر تغییر واقعی وضعیت در بازی همچنان از `StateChanged` استفاده می‌کند.

### QuestNotificationController.cs
- اتصال به LevelFlowController.
- اعلان برای تغییر هدف پس از بازشدن مکانیزم.
- اعلان آغاز رویارویی Guardian.
- اعلان شکست Guardian و هدف بعدی.
- اعلان بازگشت Guardian پس از Respawn.
- اعلان تکمیل مرحله.
- صف پیام‌ها برای جلوگیری از قطع‌شدن اعلان قبلی.
- Fade in/out با CanvasGroup.
- استفاده از `Time.unscaledDeltaTime` و `WaitForSecondsRealtime` تا نمایش در زمان توقف بازی نیز ادامه داشته باشد.
- CanvasGroup به‌صورت غیرتعاملی تنظیم می‌شود و لمس را مسدود نمی‌کند.
- متد عمومی `ShowNotification(string)` برای پیام‌های سفارشی.
- هنگام غیرفعال‌شدن کنترلر، صف پاک و Coroutine متوقف می‌شود.

### مستندات
- `Assets/Game/Scripts/UI/QUEST_NOTIFICATION_SETUP.md` اضافه شد.
- راهنمای Level Flow و Save به‌روزرسانی شدند.

## اتصال موردنیاز در Unity Editor
- ساخت Panel اعلان روی Canvas.
- افزودن CanvasGroup و Text.
- اتصال فیلدهای Notification Root، Canvas Group و Notification Text.
- قرار دادن QuestNotificationController روی GameObject همیشه فعال و خارج از پنل اعلان.
- تنظیم محل پنل با توجه به HUD و Safe Area گوشی.

## مقادیر اولیه
- Fade duration: 0.2s
- Visible duration: 2.4s
- Queue gap: 0.15s

## کنترل جلوگیری از اعلان کاذب
- هنگام Load، رویداد StateRestored وضعیت آخر را بدون اعلان ثبت می‌کند.
- StateChanged پس از آن همان وضعیت را دریافت می‌کند؛ چون وضعیت تغییر نکرده، اعلان ساخته نمی‌شود.
- در تغییر واقعی وضعیت، اعلان مناسب وارد صف می‌شود.

## محدودیت‌ها و آزمون
- پنل، Canvas، Prefab، فونت و اتصال Inspector در این مرحله ساخته نشده‌اند.
- کامپایل Unity، Play Mode، تست صف چند اعلان، Pause/Time.timeScale، بررسی راست‌چین فارسی و تست Android انجام نشده‌اند.
- هیچ ادعایی درباره اجرای واقعی یا ساخت APK وجود ندارد.
