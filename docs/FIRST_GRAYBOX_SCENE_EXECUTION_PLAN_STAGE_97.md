# مرحله ۹۷ — نقشه اجرایی ساخت اولین صحنه Graybox

تاریخ: 2026-12-24  
نسخه ثبت‌شده Unity: 6000.7.0f1  
نام قطعی فایل صحنه: `Assets/Game/Scenes/L01_EchoingRavine.unity`  
وضعیت: طراحی و همسان‌سازی اسناد؛ بدون ساخت صحنه یا اجرای Unity Editor

## ۱. اصلاح اختلاف‌های اسناد قبلی

در بازبینی اسناد قبلی دو اختلاف پیدا شد و اصلاح گردید:

- نقشه صحنه مرحله ۴۴ هنوز نسخه قدیمی Unity `6000.6.12f1` را نوشته بود؛ با نسخه فعلی ثبت‌شده پروژه، یعنی `6000.7.0f1`، همسان شد.
- نام فایل صحنه در بعضی اسناد `EchoingRavine.unity` و در بعضی `L01_EchoingRavine` بود. نام واحد `L01_EchoingRavine.unity` انتخاب و در اسناد راه‌اندازی مرتبط یکسان شد.

## ۲. ساختار قطعی پیشنهادی Hierarchy

```text
L01_EchoingRavine
├── _Systems
│   ├── LevelFlowController
│   └── LocalSaveService
├── Environment
│   ├── Zone_A_WakingPlatform
│   ├── Zone_B_StonePath
│   ├── Zone_C_EchoHall
│   ├── Zone_D_GuardianArena
│   ├── Zone_E_Exit
│   ├── Cliffs_And_Ruins
│   └── Lighting
├── Gameplay
│   ├── SpawnPoints
│   │   ├── AriaSpawn
│   │   └── GuardianSpawn
│   ├── Checkpoints
│   │   └── StartCheckpoint
│   ├── CrystalMechanism
│   ├── MainGate
│   ├── GuardianEncounterZone
│   └── LevelExitZone
├── Characters
│   ├── Aria_Player
│   │   └── InteractionOrigin
│   └── IronstoneGuardian
├── MainCamera
└── UI
    ├── Canvas_MobileHUD
    ├── EventSystem
    ├── MobileControls
    ├── PlayerHUD
    ├── TargetLockHUD
    ├── BossHUD
    ├── InteractionPrompt
    ├── QuestNotifications
    └── QuestJournal
```

این نام‌گذاری یک نقشه اجرایی است؛ هیچ‌کدام از این GameObjectها هنوز در Unity ساخته نشده‌اند. آبجکت‌های Audio یا Manager جداگانه تا زمانی که سیستم واقعی و موردنیازشان وجود نداشته باشد اضافه نشوند.

## ۳. اتصال‌های اصلی بازیکن

روی ریشه `Aria_Player`، در Graybox اولیه:

- `CharacterController`
- `AriaPlayerInput`
- `AriaPlayerMotor`
- `AriaHealth`
- `AriaEnergy`
- `AriaCombatController`
- `AriaDeathRespawnController`
- `ResonancePulseController`
- `AriaInteractionController`
- `ReflectiveGuardController)

اتصال‌های مهم Inspector:

- Motor → همان PlayerInput و Transform دوربین اصلی.
- Health → همان ReflectiveGuardController و PlayerMotor.
- Combat → همان PlayerInput، AriaEnergy و TargetLock.
- DeathRespawn → Health، Motor، Input، Combat، TargetLock، SaveService، AriaSpawn و آرایه دشمنان قابل بازنشانی.
- ResonancePulse → همان PlayerInput و AriaEnergy.
- Interaction → همان PlayerInput و Transform فرزند InteractionOrigin.

AriaAnimatorBridge تا زمان آماده‌شدن مدل، Animator Controller و کلیپ‌های واقعی اضافه نشود.

## ۴. اتصال دوربین و هدف‌گیری

روی `MainCamera`:

- `Camera`
- `AriaCameraController`
- `AriaTargetLockController`
- یک AudioListener فعال در کل صحنه، نه چند نمونه.

ارجاع‌ها:

- CameraController.target → ریشه بازیکن.
- CameraController.playerInput → ورودی همان بازیکن.
- TargetLock.gameplayCamera → Camera همین شیء.
- TargetLock.cameraController → CameraController همین شیء.
- PlayerMotor.cameraTransform → Transform همین دوربین.

لایه دشمن باید جداگانه تعریف شود و LayerMask قفل هدف/حملات فقط Colliderهای مناسب را ببیند. تنظیم نهایی LayerMask باید در Inspector و Play Mode بررسی شود.

## ۵. اتصال نگهبان

روی ریشه `IronstoneGuardian`:

- `CharacterController`
- `EnemyHealth`
- `IronstoneGuardianAI`
- `BossPoiseController`
- `BossPhaseController`
- `EnemyWorldPersistence`
- `BossEncounterPersistence`

اتصال‌های لازم:

- Guardian AI.target → Transform آریا.
- Guardian AI.targetHealth → AriaHealth همان آریا.
- BossEncounterPersistence و EnemyWorldPersistence → LocalSaveService.
- LevelFlowController.guardianHealth → دقیقاً EnemyHealth همین نگهبان.
- DeathRespawn.enemiesToReset → IronstoneGuardian همین صحنه.

GuardianAnimatorBridge تا آماده‌شدن Animator و کلیپ‌های واقعی به مرحله بعد موکول شود.

## ۶. منطق واقعی جریان مرحله

نام‌های واقعی enum در کد فعلی `LevelFlowController.StageState` هستند:

`Exploring → MechanismActivated → GuardianEncounter → GuardianDefeated → LevelCompleted`

اتصال واقعی:

1. بازشدن موفق `ResonanceGate` رویداد `Opened` را منتشر می‌کند و LevelFlow به `MechanismActivated` می‌رود.
2. Trigger با `LevelFlowZone.ZoneType.GuardianEncounter`، متد `NotifyGuardianEncounterStarted()` را فراخوانی می‌کند.
3. رویداد `EnemyHealth.Defeated` از نگهبان مشخص‌شده، وضعیت را به `GuardianDefeated` می‌برد.
4. Trigger خروج با `LevelFlowZone.ZoneType.LevelExit`، متد `NotifyExitReached()` را فراخوانی می‌کند.
5. فقط پس از پذیرش این انتقال، `LevelCompleted` منتشر می‌شود.

بنابراین از رویدادهای فرضی و نام‌گذاری‌شده در نقشه قدیمی استفاده نکنید؛ از همین رویدادها و متدهای موجود در کد بهره ببرید.

## ۷. UI و کنترل لمسی

Canvas باید شامل موارد زیر باشد:

- EventSystem با Input Module سازگار با تنظیمات Active Input Handling پروژه.
- Canvas و GraphicRaycaster.
- جوی‌استیک با Background و Handle و AriaVirtualJoystick.
- ناحیه شفاف سمت راست با Raycast Target فعال و AriaTouchLookArea.
- دکمه‌های UI متصل به متدهای Press متناظر در AriaPlayerInput.
- HUD سلامت و انرژی، هدف، باس، اعلان مأموریت و تعامل.

کد فعلی از `UnityEngine.UI` و `UnityEngine.EventSystems` استفاده می‌کند و مستقیماً به APIهای Input System وابسته نیست. با این حال، وجود EventSystem و انتخاب Input Module درست برای دریافت لمس باید در Editor و Play Mode تأیید شود.

## ۸. ترتیب ساخت و تست Graybox

1. ساخت صحنه و ذخیره آن با نام قطعی.
2. ساخت زمین، دیوارهای ساده و پنج ناحیه با Primitiveها.
3. ساخت آریا با Capsule و CharacterController؛ اتصال حرکت و دوربین.
4. تست حرکت و چرخش دوربین در A و B، پیش از افزودن دشمن.
5. ساخت سازوکار و دروازه ساده در C؛ اتصال تعامل و ذخیره وضعیت.
6. ساخت Guardian در D؛ اتصال سلامتی، AI و سیستم‌های Boss.
7. ساخت Trigger مواجهه و خروج و اتصال LevelFlow.
8. ساخت Canvas، EventSystem، کنترل لمسی و HUD.
9. اتصال CheckpointBeacon و SaveService.
10. اجرای مسیر کامل در Play Mode، رفع خطاها و سپس ساخت Development APK برای تست گوشی.

در هر گام فقط همان بخش جدید آزمایش شود؛ تا گام قبلی تأیید نشده، چند سیستم جدید را هم‌زمان اضافه نکنید.

## ۹. معیار پذیرش صحنه اول

- آریا از Spawn درست ظاهر شود و حرکت/دوربین کار کنند.
- لمس جوی‌استیک و ناحیه چرخش دوربین به‌درستی به ورودی بازیکن برسند.
- تعامل با سازوکار دروازه را باز کند و وضعیت آن پس از بارگذاری Save بازیابی شود.
- Trigger مواجهه فقط پس از فعال‌شدن سازوکار، نبرد را شروع کند.
- شکست همان Guardian تعیین‌شده ثبت شود و مرحله به وضعیت صحیح برسد.
- خروج پیش از شکست Guardian مرحله را کامل نکند.
- پس از شکست Guardian و ورود به خروجی، مرحله کامل شود.
- Save، Respawn و قفل هدف در چرخه بازی بررسی شوند.
- هیچ فیلد حیاتی Inspector خالی نماند و خطاهای Console ثبت و رفع شوند.

## ۱۰. اصلاحات اسنادی ثبت‌شده

- `docs/ECHOING_RAVINE_SCENE_BLUEPRINT.md`: نسخه Unity، نام صحنه، وضعیت‌های واقعی و توالی رویدادها همسان شد.
- `docs/SCENE_COMPONENT_WIRING_MAP.md`: نام فایل صحنه همسان شد.
- `docs/UNITY_PROJECT_SETUP.md`: مسیر صحنه به نام قطعی تغییر کرد.
- `docs/FIRST_UNITY_EDITOR_RUN.md`: مسیر صحنه به نام قطعی تغییر کرد.
- `docs/FIRST_UNITY_EDITOR_SESSION_PLAN_STAGE_91.md`: مسیر صحنه به نام قطعی تغییر کرد.

هر پنج فایل پس از ثبت دوباره از GitHub دریافت و محتوای آن‌ها بررسی شد.

## ۱۱. محدودیت‌های صریح

- هیچ فایل صحنه `.unity`، Prefab، مدل، متریال یا Animator ساخته نشده است.
- هیچ ارجاع Inspector تنظیم نشده است.
- Unity Editor باز نشده و هیچ کامپایل، Play Mode، APK یا تست دستگاه انجام نشده است.
- این مرحله فقط نقشه اجرایی و اسناد را همسان کرده است؛ تست عملکرد باید در Unity روی رایانه انجام شود.
- هیچ سرویس پولی یا اعتبار تولید رسانه‌ای استفاده نشده است.

**وضعیت مرحله ۹۷: نقشه اجرایی اولین صحنه آماده است؛ ساخت واقعی صحنه همچنان منتظر Unity Editor است.**
