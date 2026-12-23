# گزارش مرحله ۶۸ — چرخه عمر اتصال رویدادها

وضعیت: تغییرات کد و مستندات در شاخه main ثبت شده‌اند؛ آزمون Unity انجام نشده است.

## هدف

بازبینی چرخه اتصال و قطع رویدادها در اجزای سلامت دشمن، هوش مصنوعی نگهبان، سیستم Poise، انیماتور، قفل هدف و رابط کاربری باس؛ با تمرکز بر جلوگیری از باقی‌ماندن شنونده‌های غیرفعال و اتصال تکراری.

## یافته‌ها

- `IronstoneGuardianAI` هنگام شکست مؤلفه خودش را غیرفعال می‌کند، اما نسخه قبلی شنونده‌های `EnemyHealth.Defeated` و `StaggerTriggered` را تا زمان نابودی GameObject نگه می‌داشت.
- `EnemyHealth` نیز اتصال به رویدادهای `BossPoiseController` را در `Awake` برقرار و فقط در `OnDestroy` قطع می‌کرد؛ بنابراین غیرفعال‌شدن موقت مؤلفه، اتصال را حفظ می‌کرد.
- الگوی اتصال و قطع در چند جزء دیگر مانند `GuardianAnimatorBridge`، `BossPhaseController`، `BossHUDController`، `AriaAnimatorBridge`، `AriaTargetLockController` و `LevelFlowController` از قبل در `OnEnable`/`OnDisable` مدیریت می‌شد.

## تغییرات

### ۱. EnemyHealth.cs

- مقداردهی اولیه سلامت در `Awake` باقی ماند.
- اتصال به `PoiseChanged` و `PoiseBroken` به `OnEnable` منتقل شد.
- قطع هر دو اتصال به `OnDisable` منتقل شد.
- پیش از اتصال مجدد، حذف همان handler انجام می‌شود تا فعال‌سازی تکراری باعث ثبت چندباره نشود.

### ۲. IronstoneGuardianAI.cs

- دریافت ارجاع‌های لازم در `Awake` باقی ماند.
- اتصال به `Defeated` و `StaggerTriggered` به `OnEnable` منتقل شد.
- قطع هر دو اتصال به `OnDisable` منتقل شد.
- پیش از اتصال مجدد، handlerها حذف می‌شوند تا هر رویداد فقط یک بار توسط این مؤلفه پردازش شود.
- هنگام شکست، غیرفعال‌شدن AI باعث قطع شنونده‌ها می‌شود؛ هنگام بازگشت از Respawn، فعال‌شدن AI اتصال‌ها را دوباره برقرار می‌کند.

### ۳. مستندات

- `Assets/Game/Scripts/Enemies/ENEMY_SETUP.md` با توضیح رفتار جدید و چک‌لیست آزمون Unity به‌روزرسانی شد.

## فایل‌های تغییرکرده

- `Assets/Game/Scripts/Enemies/EnemyHealth.cs`
- `Assets/Game/Scripts/Enemies/IronstoneGuardianAI.cs`
- `Assets/Game/Scripts/Enemies/ENEMY_SETUP.md`
- `docs/EVENT_LIFECYCLE_STAGE_68.md`

## موارد بررسی‌شده ولی بدون تغییر

- `GuardianAnimatorBridge`: اتصال‌ها در `OnEnable` و قطع در `OnDisable` انجام می‌شود.
- `BossPhaseController`: اتصال سلامت در `OnEnable` و قطع در `OnDisable` انجام می‌شود.
- `BossHUDController`: اتصال رویدادهای سلامت، Poise، فاز و هشدار حمله با چرخه فعال/غیرفعال‌شدن HUD هماهنگ است.
- `AriaTargetLockController`: هنگام تغییر یا پاک‌شدن هدف، رویداد شکست هدف قبلی را لغو اشتراک می‌کند.
- `AriaAnimatorBridge` و `LevelFlowController`: اتصال‌ها در `OnEnable` و قطع در `OnDisable` مدیریت می‌شوند.

## محدودیت آزمون

- فایل‌ها از GitHub پس از ثبت تغییرات دوباره دریافت و بازبینی می‌شوند.
- کامپایل Unity، Play Mode، آزمون فعال/غیرفعال‌کردن مؤلفه‌ها، آزمون Respawn و آزمون دستگاه Android انجام نشده‌اند.
- بنابراین این مرحله یک اصلاح و بازبینی در سطح کد منبع است و تأیید اجرایی محسوب نمی‌شود.

## چک‌لیست لازم در Unity

1. چند بار AI نگهبان را فعال و غیرفعال کنید و مطمئن شوید برای هر رویداد فقط یک واکنش رخ می‌دهد.
2. نگهبان را شکست دهید و بررسی کنید AI غیرفعال شود ولی Animator فرصت اجرای انیمیشن شکست را داشته باشد.
3. بازگشت نگهبان از Respawn را بررسی کنید و سپس واکنش آن به Stagger را دوباره آزمایش کنید.
4. تغییرات Poise را در زمان فعال‌بودن EnemyHealth بررسی کنید.
5. پس از چند چرخه شکست و Respawn، نبود واکنش‌های تکراری یا HUD قدیمی را بررسی کنید.