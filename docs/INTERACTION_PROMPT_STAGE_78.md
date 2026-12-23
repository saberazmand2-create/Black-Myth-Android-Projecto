# گزارش مرحله ۷۸ — رابط تعامل با محیط

## پیش‌نیازهای بررسی‌شده
فایل‌های واقعی `AriaInteractionController.cs`, `IPlayerInteractable.cs`, `AriaPlayerInput.cs`, `CrystalEnergyPickup.cs`, `WorldDoorInteractable.cs` و راهنمای Abilities بررسی شدند.

سیستم انتخاب هدف و ورودی تعامل از قبل وجود داشت؛ این مرحله رابط UI را به آن متصل می‌کند، نه اینکه یک سیستم تعامل موازی بسازد.

## تغییرات
- `AriaInteractionController.cs`: افزودن ویژگی فقط‌خواندنی `CurrentPrompt` برای همگام‌سازی UI هنگام فعال‌شدن HUD.
- فایل جدید `Assets/Game/Scripts/UI/InteractionPromptHUD.cs`:
  - گوش‌دادن به رویداد `PromptChanged`.
  - نمایش یا پنهان‌کردن متن تعامل.
  - نمایش یا پنهان‌کردن دکمه لمسی تعامل.
  - فراخوانی `AriaPlayerInput.PressInteract()` از رویداد OnClick دکمه.
  - لغو اشتراک رویداد در `OnDisable`.
- فایل جدید `Assets/Game/Scripts/UI/INTERACTION_PROMPT_SETUP.md`: راهنمای ساخت و اتصال UI.

## سازگاری زبانی
متن‌های پیش‌فرض موجود برای کریستال و در به انگلیسی هستند. راهنما تأکید می‌کند متن اشیای جدید نیز انگلیسی وارد شود تا با تصمیم زبان اصلی بازی هماهنگ بماند.

## محدودیت‌ها
- هیچ Canvas، Prefab، Button یا صحنه‌ای در Unity ساخته نشده است.
- اتصال Inspector و Button OnClick نیازمند Unity Editor است.
- کامپایل Unity، Play Mode، تست لمس، Safe Area، نسبت تصویر و دستگاه Android انجام نشده‌اند.
- بررسی Line of Sight در این مرحله اضافه نشده است.
