# نقشه اتصال اسکریپت‌ها به صحنه اول — Stage 45
نسخه: 1.0
وضعیت: ممیزی اتصال و برنامه چیدمان Inspector؛ هنوز هیچ صحنه یا Prefab ساخته و در Unity آزمایش نشده
مخزن: `saberazmand2-create/Black-Myth-Android-Projecto`
نام فایل صحنه هدف: `L01_EchoingRavine.unity`

## 1. هدف
این سند مشخص می‌کند اسکریپت‌های موجود روی کدام GameObject قرار بگیرند، چه ارجاع‌هایی در Inspector لازم دارند و کدام اجزای صحنه هنوز ساخته نشده‌اند. این سند بر پایه بازخوانی فایل‌های فعلی GitHub تهیه شده است؛ وجود یک کلاس در مخزن به معنی اتصال یا آزمایش آن در صحنه نیست.

## 2. نتیجه ممیزی
فایل‌های اصلی بازیکن، دوربین، مبارزه، دشمن، توانایی، ذخیره و HUD بررسی شدند. نتیجه مهم:
- منطق‌های پایه زیادی به شکل اسکریپت C# در مخزن وجود دارند.
- هنوز صحنه `.unity` و Prefab واقعی در مخزن وجود ندارد.
- فایل‌های `.meta` برای دارایی‌های Unity هنوز تولید نشده‌اند.
- بنابراین هیچ‌یک از ارجاع‌های Inspector در این سند هنوز تنظیم‌شده یا تأییدشده محسوب نمی‌شوند.
- برای اتصال نهایی، Unity Editor لازم است.

## 3. نقشه GameObjectها و کامپوننت‌ها

### 3.1 بازیکن — `Aria_Player`
GameObject ریشه بازیکن:
- `CharacterController` — لازم؛ `AriaPlayerMotor` این کامپوننت را با RequireComponent مطالبه می‌کند.
- `AriaPlayerInput`
- `AriaPlayerMotor`
- `AriaHealth`
- `AriaEnergy`
- `AriaCombatController`
- `AriaDeathRespawnController`
- `ResonancePulseController`
- `AriaInteractionController`
- `ReflectiveGuardController` — برای دفاع و پنجره Parry.
- `AriaAnimatorBridge` — فقط وقتی مدل و Animator واقعی آماده شد.

ارجاع‌های Inspector:
- Motor.playerInput ← همان AriaPlayerInput روی ریشه بازیکن.
- Motor.cameraTransform ← Transform دوربین اصلی؛ پس از ساخت دوربین.
- Health.reflectiveGuard ← ReflectiveGuardController روی بازیکن.
- Health.playerMotor ← AriaPlayerMotor روی بازیکن.
- Combat.playerInput ← AriaPlayerInput.
- Combat.energy ← AriaEnergy.
- Combat.targetLock ← AriaTargetLockController روی سیستم دوربین/گیم‌پلی.
- DeathRespawn.playerHealth ← AriaHealth.
- DeathRespawn.playerMotor ← AriaPlayerMotor.
- DeathRespawn.playerInput ← AriaPlayerInput.
- DeathRespawn.playerCombat ← AriaCombatController.
- DeathRespawn.saveService ← LocalSaveService در صحنه.
- DeathRespawn.fallbackSpawnPoint ← AriaSpawn.
- DeathRespawn.enemiesToReset ← فهرست دشمنان این صحنه، در نسخه اول شامل IronstoneGuardian.
- ResonancePulse.playerInput ← AriaPlayerInput.
- ResonancePulse.energy ← AriaEnergy.
- Interaction.playerInput ← AriaPlayerInput.
- Interaction.interactionOrigin ← نقطه جلوی آریا؛ یک Transform فرزند مانند `InteractionOrigin`.

نکته: از ساخت چند نمونه از AriaPlayerInput یا AriaHealth خودداری شود؛ کنترلرهای بازیکن باید به همان نمونه ریشه متصل باشند.

### 3.2 دوربین — `MainCamera`
روی دوربین اصلی:
- `Camera`
- `AriaCameraController`
- `AriaTargetLockController)
- در صورت نیاز AudioListener (فقط یک AudioListener فعال در صحنه).

ارجاع‌ها:
- AriaCameraController.target ← Transform بازیکن.
- AriaCameraController.playerInput ← AriaPlayerInput بازیکن.
- AriaTargetLockController.gameplayCamera ← Camera همین GameObject.
- AriaTargetLockController.cameraController ← AriaCameraController همین GameObject.
- AriaPlayerMotor.cameraTransform ← Transform همین دوربین.

قفل هدف:
- لایه اختصاصی دشمن مانند `Enemy` ساخته شود.
- لایه انتخاب هدف فقط شامل لایه‌های مناسب دشمن باشد.
- برخوردهای محیطی و Triggerها در لایه هدف قرار نگیرند.
- در صورت نبود دوربین یا هدف معتبر، قفل هدف نباید به‌عنوان قابلیت تست‌شده فرض شود.

### 3.3 رابط لمسی — `Canvas_MobileHUD`
ساختار UI پیشنهادی:
- Canvas با Render Mode مناسب موبایل.
- EventSystem فعال.
- جوی‌استیک با Background و Handle.
- ناحیه کشیدن دوربین.
- دکمه‌های ضربه، جاخالی، دفاع، توانایی، تعامل و قفل هدف.
- نوار سلامتی و انرژی.
- نشانگر هدف و HUD دشمن.

اتصال‌ها:
- `AriaVirtualJoystick` روی عنصر جوی‌استیک؛ background ← RectTransform پس‌زمینه، handle ← RectTransform دستگیره، playerInput ← ورودی بازیکن.
- `AriaTouchLookArea` روی ناحیه شفاف سمت راست؛ playerInput ← ورودی بازیکن.
- دکمه‌های UI باید متدهای Press مربوط به AriaPlayerInput را فراخوانی کنند. هر دکمه باید فقط یک رویداد ورودی معتبر ایجاد کند.
- `AriaResourceHUD` به AriaHealth، AriaEnergy و دو Slider مربوط وصل شود.
- `AriaTargetLockHUD` به TargetLock، دوربین، Canvas، Marker، Slider سلامتی دشمن و Text فاصله متصل شود.
- `BossHUDController` به EnemyHealth، BossPoiseController، BossPhaseController، IronstoneGuardianAI و عناصر UI خودش متصل شود.

توجه: اسکریپت‌های HUD از Unity UI و نوع Text قدیمی استفاده می‌کنند. در اولین اجرای Unity باید بررسی شود که اجزای UI مورد نیاز در نسخه نصب‌شده قابل استفاده‌اند؛ مهاجرت به TextMeshPro بدون بررسی و تصمیم جداگانه انجام نشود.

### 3.4 دشمن — `IronstoneGuardian`
روی ریشه دشمن:
- `CharacterController` — لازم.
- `EnemyHealth`
- `IronstoneGuardianAI`
- `BossPoiseController`
- `BossPhaseController`
- `GuardianAnimatorBridge` — پس از آماده‌شدن مدل، Animator و کلیپ‌ها.

ارجاع‌ها:
- IronstoneGuardianAI.target ← Transform بازیکن.
- IronstoneGuardianAI.targetHealth ← AriaHealth بازیکن.
- لایه ریشه و Colliderهای دشمن در لایه `Enemy` قرار گیرند.
- BossHUDController.bossHealth ← EnemyHealth دشمن.
- BossHUDController.bossPoise ← BossPoiseController دشمن.
- BossHUDController.bossPhases ← BossPhaseController دشمن.
- BossHUDController.bossAI ← IronstoneGuardianAI دشمن.
- AriaDeathRespawnController.enemiesToReset ← IronstoneGuardianAI دشمن.

برای جلوگیری از ارجاع اشتباه، Target و TargetHealth هر دو باید از همان بازیکن صحنه باشند. برخوردهای حمله و موانع میدان نیز باید با LayerMaskهای دشمن تنظیم شوند.

### 3.5 سازوکار کریستالی و دروازه
- شیء قابل تعامل باید Collider مناسب داشته باشد.
- کامپوننت قابل تعامل باید از رابط `IPlayerInteractable` یا کلاس سازگار پروژه استفاده کند.
- لایه آن باید در `interactableLayers` کنترلر تعامل بازیکن و در صورت نیاز ResonancePulse قرار گیرد.
- `ResonanceGate` روی ریشه دروازه قرار گیرد؛ `gateVisual` به Transform بخش متحرک دروازه متصل شود.
- Collider دروازه باید طوری تنظیم شود که هنگام بازشدن مسیر را مسدود نکند.
- سازوکار و دروازه باید رویداد مرحله را به LevelFlow متصل کنند؛ LevelFlow هنوز باید جداگانه ساخته و بررسی شود.

### 3.6 ذخیره و نقطه بازرسی
یک GameObject مانند `_Systems`:
- `LocalSaveService`

ارجاع‌ها:
- playerRoot ← Transform ریشه Aria_Player.
- playerHealth ← AriaHealth.
- playerEnergy ← AriaEnergy.
- initialLevelId مطابق شناسه ثابت مرحله: `level_01_echoing_ravine`.

روی نقطه بازرسی:
- `CheckpointBeacon`
- spawnPoint ← Transform نقطه بازگشت.
- saveService ← LocalSaveService.

در نسخه اول فقط یک نقطه بازرسی نزدیک پایان تالار یا ابتدای میدان انتخاب شود. وضعیت دروازه‌ها، Pickupها و پرچم‌های مرحله هنوز به‌طور کامل در SaveData پایدار نمی‌شوند؛ نباید ادعا شود که همه وضعیت جهان پس از بستن بازی بازیابی خواهد شد.

## 4. جدول وابستگی‌های اصلی

| اسکریپت | وابستگی مستقیم/ارجاع مهم | محل پیشنهادی |
|---|---|---|
| AriaPlayerMotor | CharacterController، AriaPlayerInput، Camera Transform | Aria_Player |
| AriaCameraController | AriaPlayerInput، Target Player | MainCamera |
| AriaVirtualJoystick | Background، Handle، AriaPlayerInput | UI Joystick |
| AriaTouchLookArea | AriaPlayerInput | UI Look Area |
| AriaCombatController | Input، Energy، TargetLock | Aria_Player |
| AriaTargetLockController | Camera، CameraController، Enemy Layer | MainCamera |
| AriaHealth | ReflectiveGuard، PlayerMotor | Aria_Player |
| AriaDeathRespawnController | Health، Motor، Input، Combat، Save، Spawn، Enemy list | Aria_Player |
| IronstoneGuardianAI | CharacterController، Player Transform، Player Health | Guardian |
| ResonancePulseController | Input، Energy، Interactable Layer | Aria_Player |
| AriaInteractionController | Input، Interaction Origin، Interactable Layer | Aria_Player |
| ResonanceGate | Gate Visual Transform | Gate Root |
| LocalSaveService | Player Root، Health، Energy | _Systems |
| CheckpointBeacon | Spawn Point، Save Service | Checkpoint |
| AriaResourceHUD | Health، Energy، دو Slider | UI |
| AriaTargetLockHUD | TargetLock، Camera، Canvas، Marker، Slider، Text | UI |
| BossHUDController | EnemyHealth، Poise، Phases، Guardian AI، UI | UI |

## 5. ترتیب اتصال در Unity Editor
اتصال‌ها را به این ترتیب انجام دهید تا ارجاع‌های گمشده کمتر شوند:
1. ساخت صحنه و GameObjectهای خالی با نام‌های ثابت.
2. ساخت Aria_Player و افزودن CharacterController و اجزای پایه بازیکن.
3. ساخت MainCamera و اتصال دوربین و قفل هدف.
4. اتصال ورودی بازیکن به Motor، Combat، Interaction و توانایی‌ها.
5. ساخت Guardian و افزودن کامپوننت‌های سلامتی، AI، Poise و Phase.
6. اتصال هدف Guardian به بازیکن.
7. ساخت Canvas، EventSystem، کنترل‌های لمسی و HUD.
8. اتصال LocalSaveService و CheckpointBeacon.
9. ساخت سازوکار کریستالی، دروازه و Colliderهای تعاملی.
10. بررسی همه فیلدهای خالی در Inspector و سپس اجرای Play Mode.

## 6. چک‌لیست خطاهای رایج اتصال
- [ ] در صحنه فقط یک AriaPlayerInput فعال وجود دارد.
- [ ] بازیکن دارای CharacterController است.
- [ ] دشمن دارای CharacterController است.
- [ ] Camera Transform به Motor و CameraController متصل است.
- [ ] Camera و CameraController به TargetLock متصل‌اند.
- [ ] لایه Enemy با LayerMask قفل هدف و حملات سازگار است.
- [ ] Guardian به AriaHealth همان بازیکن اشاره می‌کند.
- [ ] همه دکمه‌های UI به ورودی صحیح متصل‌اند.
- [ ] Canvas و EventSystem فعال‌اند.
- [ ] HUDها به Slider/Textهای درست متصل‌اند.
- [ ] SaveService به بازیکن و منابع همان صحنه اشاره می‌کند.
- [ ] SpawnPoint فعال و در محل قابل عبور قرار دارد.
- [ ] Collider سازوکار در لایه تعاملی قرار دارد.
- [ ] دروازه پس از بازشدن Collider مسدودکننده ندارد.
- [ ] Enemy list در DeathRespawn شامل دشمن قابل بازنشانی است.
- [ ] هیچ فیلد حیاتی Inspector بدون مقدار باقی نمانده است.

## 7. مواردی که هنوز باید ساخته یا تعیین شوند
1. صحنه واقعی `L01_EchoingRavine.unity`.
2. Prefab واقعی آریا و نگهبان؛ در حال حاضر می‌توان برای Graybox از Capsule و Cube استفاده کرد.
3. Canvas و دکمه‌های واقعی UI و اتصال رویدادهای آن‌ها.
4. مدل‌ها، Rigها، Animator Controllerها و Animation Clipهای نهایی.
5. LevelFlowController و اتصال رویدادهای ورود/خروج نواحی.
6. پیاده‌سازی و اتصال کامل وضعیت ذخیره دروازه‌ها و Pickupها، اگر بازیابی این وضعیت لازم باشد.
7. تست واقعی برخوردها، دوربین، لمس، ذخیره و Respawn در Play Mode و روی Android.

## 8. محدودیت ممیزی
- این بررسی، بازخوانی کد و استخراج وابستگی‌های آشکار و فیلدهای SerializeField است؛ کامپایلر Unity اجرا نشده است.
- وجود فیلد یا متد در کد تضمین نمی‌کند که همه سناریوها درست کار می‌کنند.
- هیچ اتصال Inspector، صحنه، Prefab، فایل meta یا APK در این مرحله ساخته نشده است.
- برای اجرای چک‌لیست اتصال به Unity Editor روی رایانه یا محیط سازگار نیاز است.
- هیچ سرویس پولی یا اعتبار تولید رسانه‌ای استفاده نشده است.

## 9. تصمیم نهایی مرحله 45
نقشه اتصال اجزای موجود به صحنه ثبت شد. در گام بعد باید پیش از ساخت بصری، کمبودهای معماری لازم برای اجرای کامل جریان مرحله (به‌ویژه LevelFlow و وضعیت پایان مرحله) بررسی و اولویت‌بندی شوند. تا آن زمان، هیچ اتصال یا تستی را انجام‌شده تلقی نکنید.
