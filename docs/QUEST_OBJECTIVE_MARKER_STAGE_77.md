# گزارش مرحله ۷۷ — نشانگر هدف مأموریت

## هدف
افزودن یک نشانگر مقصد در جهان بازی که بر اساس وضعیت فعلی مأموریت Echoing Ravine تغییر کند.

## بررسی پیش‌نیاز
پیش از پیاده‌سازی، نسخه فعلی `LevelFlowController.cs`، `LevelObjectiveHUD.cs` و راهنماهای مراحل ۷۵ و ۷۶ خوانده شدند. رویدادهای `StateChanged` و `StateRestored` برای همگام‌سازی UI موجود هستند؛ بنابراین تغییری در منطق جریان مرحله لازم نبود.

## تغییرات
- فایل جدید `Assets/Game/Scripts/UI/QuestObjectiveMarkerController.cs`:
  - انتخاب مقصد از روی StageState.
  - پشتیبانی از چهار مقصد: دروازه، میدان نگهبان، خود نگهبان و خروج.
  - قرارگیری نشانگر با Offset قابل تنظیم.
  - چرخش نشانگر World Space به سمت دوربین.
  - نمایش فاصله تقریبی به متر.
  - پنهان‌شدن نشانگر پس از تکمیل مرحله یا نبود مقصد.
  - گوش‌دادن به StateChanged و StateRestored و لغو اشتراک در OnDisable.
- فایل جدید `Assets/Game/Scripts/UI/QUEST_OBJECTIVE_MARKER_SETUP.md` برای ساخت و اتصال اجزا در Unity Editor.

## نگاشت وضعیت به مقصد
| وضعیت | مقصد |
|---|---|
| Exploring | Resonance Gate |
| MechanismActivated | Guardian Arena |
| GuardianEncounter | Guardian |
| GuardianDefeated | Ravine Exit |
| LevelCompleted | Hidden |

## محدودیت‌ها
- هیچ صحنه، Canvas، Prefab، مدل یا آیکون هنری ساخته نشده است.
- اتصال Transformها و تنظیم World Space Canvas نیازمند Unity Editor است.
- کامپایل C# در Unity، Play Mode، بررسی چرخش و مقیاس نشانگر، بررسی UI در نسبت تصویرهای مختلف و تست Android انجام نشده‌اند.
- بنابراین این مرحله از نظر مخزن ثبت شده است، اما صحت اجرایی در Unity هنوز تأیید نشده است.
