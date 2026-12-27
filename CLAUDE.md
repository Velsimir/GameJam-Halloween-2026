# GameJam Halloween 2026 — хоррор от первого лица

## Стек
- Unity 6000.3.8f1, URP 17.3, C#; платформа — ПК (клавиатура + мышь).
- Геймплей — LeoEcs Lite (`com.leopotam.ecslite`) + Zenject (Extenject).
- R3 (реактивные свойства ввода), UniTask (асинхронщина, загрузка), Cinemachine 3.1 (камера),
  Input System 1.18 (`Assets/InputActions.inputactions`, сгенерированный `Assets/InputActions.cs`).
- Текст — Typecraft (`Packages/com.velsi.typecraft`, локальный пакет) поверх TMP + TMPEffects +
  Unity Localization. Строки — `Assets/Game/Resources/Localization/Localization.csv`
  и `Resources/Configs/Typecraft/`. Сам пакет не править.
- NuGet-пакеты — `Assets/Packages/` (R3, UniTask), не править.

## Архитектура

Профиль: `LEOECS-LITE` (`~/.claude/Database/unity-architectures/LEOECS-LITE.md`) — геймплей.
Снаружи ECS — голый Zenject без фундамента `ZENJECT-MVP` (нет `MetaInstaller`, сейвов, страниц UI).
Корень кода: `Assets/Game/Scripts/`. Неймспейс: `Game.Scripts.*` по папкам.
Точка входа: `Init` → `InitSceneInstaller` → `GameBootstrapper` → `PlayRoom` →
`PlaySceneInstaller` → `EcsStartup` (Zenject `IInitializable`/`ITickable`).

Отличия от профиля:
- config: SO-конфиги приходят в системы через конструктор (`new PlayerMovementSystem(_gameConfigs.PlayerConfig)`),
  authoring тоже читает `GameConfigs` через `[Inject]`.
- lifetime: `EcsWorld` живёт в ProjectContext (`EcsWorldProvider`), системы — со сценой; см. «Ловушки».
- layer-boundary: Simulation-системы трогают Unity напрямую (`CharacterController.Move`,
  `Physics.SphereCast`, `Transform`) — так принято здесь, новым системам можно так же.
- input: `InputService` (R3 `ReactiveProperty`, проектный синглтон) → `PlayerInputSystem` пишет
  в компоненты игрока; фронт нажатия считается в системе.
- save-participant: сейвов нет.
- ui-entry: UI-системы нет — `Canvas` в сцене `PlayRoom`; мост ECS → UI делать
  Presentation-системой или view-MonoBehaviour, читающим мир/сервис.
- event-bus: MessagePipe не подключён; события — однокадровые компоненты + Cleanup-система.

## Где что лежит
- Код — `Assets/Game/Scripts/`: `ECS/{Authoring,Components/<Фича>,Systems/<Фича>}`, `Services/`,
  `Configs/` (SO), `Dependencies/` (инсталлеры), `Views/`.
- Сцены — `Assets/Game/Scenes/Init.unity` (бут), `PlayRoom.unity` (игровая).
- Конфиги — `Assets/Game/Resources/Configs/`, корневой `GameConfigs.asset` через `ConfigsInstaller`.
- Префабы — `Assets/Game/Resources/Prefabs/` (`Player`, `Loading/Curtain`).
- `_TypecraftDocs*`, `_TypecraftTmp` — служебное пакета, не трогать.
- Ретро-эффекты PSX и VHS: код `Scripts/Rendering/{PSX,VHS}/`, шейдеры `Resources/Shaders/{PSX,VHS}/`, профили
  `Resources/Configs/Rendering/` (`PSX_Default`, `VHS_Subtle`, `VHS_Heavy`); в сценах Volume `RetroFX`,
  `RetroFX_VHS`, `RetroFX_VHS_Heavy` (вес ведёт `VhsBoost`), правятся в инспекторе Volume, в т.ч. в Play Mode;
  подробности — `Docs/Retro-FX.md`, `Docs/PSX-Guide.md`.

## Конвенции
- Новая механика = компоненты-структуры в `ECS/Components/<Фича>/`, системы в
  `ECS/Systems/<Фича>/`, регистрация в `EcsStartup` в нужной стадии
  (Input → Simulation → Presentation → Debug → Cleanup).
- Одноразовые события (`InteractionRequest`) чистятся в Cleanup-стадии.
- MonoBehaviour-объекты сцены заводят сущность в `*Authoring.Start()` через `IEcsWorldProvider`
  (`[Inject]`). Интерактивный объект — наследник `InteractionObjectAuthoring`
  (`AddSpecificTag`), слой 6 выставляется автоматически.
- Настраиваемые числа — в SO-конфиг (`Configs/`), не хардкодом в системе.
- Текст для игрока — только ключом Typecraft, не строкой в коде.
- Механики с интеракцией ставятся тестовыми экземплярами прямо в `PlayRoom` с отладочной 3D-подписью (какая механика; ключ Typecraft не нужен);
  зоны — префабы `Resources/Prefabs/Zones/` (корень = логика, `Visual`, `Label` с `LabelBillboard`). Детали — `Docs/Claude/MECHANICS.md`.

## Справка по подсистемам
- Зоны, мысли, страх, скример, бюджет пугалок, звук (`IAudioService`, `SoundDefinition`), эхо шагов, выключатели, предметы и замки,
  переходы, аномалии, `UnseenChange`, двери, глазок, зубная щётка, кровать — перед правкой любой из них прочитай `Docs/Claude/MECHANICS.md`.
- Сцена `Apartment`: блок-аут, модель квартиры, замена заглушек на модели, префабы-заглушки, проёмы — перед правкой уровня
  прочитай `Docs/Claude/LEVEL.md`.
- Дневной сценарий (`DayScenario`, `DayStep`, действия), объекты шагов, `Day01`/`Day02`, смена дня, заставка, эпизоды —
  перед правкой дней и шагов прочитай `Docs/Claude/DAYS.md`.
- Дневник (`DiaryView`, `IDiaryService`) — перед правкой прочитай `Docs/Claude/DIARY.md`.
- Ретро-эффекты PSX/VHS — `Docs/Retro-FX.md`, `Docs/PSX-Guide.md`.

## Ловушки
- `LoadingService` не показывает `Curtain` (закомментировано) — для затемнения звать
  `ICurtain` напрямую или вернуть вызовы.
- `TMPWriter`/`TMPAnimator`, добавленные на объект скриптом в редакторе, сами выключаются (`Reset`) и
  остаются выключенными в сохранённой сцене. Выключенный `TMPWriter` — нет печати и эффектов Typecraft
  (реплика показывается сразу). После `AddComponent` включать `enabled = true` и сохранять сцену.
- Play Mode с бута — меню `PlayFromBootstrap/Enebled` (`EntryPointSceneAutoLoader`).
  Какую сцену грузить после `Init` — `PlayFromBootstrap/Scene/{PlayRoom,ModelTest,Apartment}` (EditorPrefs, только в
  редакторе; в билде всегда `Playroom`). `ModelTest.unity` — копия `PlayRoom` без тестовых механик,
  моделек кладут под корень `Models`.

## Поиск по коду
Через `codegraph explore` (индекс `.codegraph/`, конфиг `codegraph.json`), не Grep.
Сцены, префабы и значения SO граф не видит — Unity CLI / Read.

## Состояние
Сделано: хождение, взгляд, камера, страх и скример, мысли, предметы, переходы, осмотр, блок-аут `Apartment`, дневной сценарий
(`Day01`, `Day02`, смена дней, «Конец»), дневник; сценарий выбирается по номеру дня, не по сцене.
Нет: остального HUD-текста, интерактивных пространств, постоянных источников страха кроме тестовой зоны, логики выхода по
лестнице вниз (задача 14), финальных моделей и текстов. `CameraCutsceneSystem` — пустая заглушка (по строке про вставание с кровати в `Docs/Claude/MECHANICS.md` может быть устарело).
