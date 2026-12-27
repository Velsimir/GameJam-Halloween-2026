# Дни: сценарий, объекты шагов, День 1, поток дня

## Как собрать новый день
Дневной сценарий — только данные: строго по шагам, активна лишь цель текущего шага.
1. Ассет `DayScenario` в `Resources/Configs/Days/` (меню `Configs/Scenario/DayScenario`): номер дня,
   ключ заголовка, список `DayStep`. Добавить его в `GameConfigs._dayScenarios`; какой день играть —
   `IDayProgressService.CurrentDay` (ProjectContext, по умолчанию 1). Нет сценария на день или день завершён —
   шагов нет, все цели отпираются и работают как обычные объекты. Ошибки шагов (пустой `TargetId` у
   `Interact`/`EnterZone`, пустой `Item` у `HasItem`, пустой `Id` у `External`) — `LogError` на старте сцены.
2. `DayStep`: `Id`, `ObjectiveKey` (пусто = скрытый шаг без карточки), мысль старта и напоминания
   (`DialogueAsset` или ключ — ключ превращается в мысль через `ThoughtDialogueFactory`), `IdleSeconds`
   (0 = без напоминаний, таймер стоит при `InputBlocked`), `TargetId`, условие: `Interact` (нажал E на цели;
   запертая `Locked` дверь без предмета и отказавший переход `TransitionDoor` не засчитываются), `EnterZone`, `HasItem` (поле `Item`),
   `External` (из кода `world.CompleteScenarioStep(stepId)` — вызывать до `DayScenarioSystem` в кадре:
   из Input/Simulation или Unity-колбэка). `StartActions`/`CompleteActions` — кнопка-выпадашка у элемента
   списка: `ThoughtAction`, `ScareAction`, `SetActiveAction`, `GiveItemAction`, `TakeItemAction`, `SoundAction` (2D).
3. На объект сцены — `ScenarioTargetAuthoring { Id }`. Рядом с `InteractionObjectAuthoring` берёт его сущность
   (дверь, подбор, осмотр); без него — своя сущность, а триггер-коллайдер даёт `EnterZone` (префаб
   `Resources/Prefabs/Zones/ScenarioZone`; срабатывает и когда игрок уже стоит в зоне на старте шага).
   Цель с `ScenarioLocked` не подсвечивается, без подсказки, на E — мысль «не сейчас» (`ScenarioConfig`,
   `Resources/Configs/Scenario/`; не чаще кулдауна и не поверх играющей мысли). Заперта цель, только пока её
   `Id` встречается в текущем или будущих шагах; после — обычный объект. Объекты без authoring
   (межкомнатные двери) не затрагиваются. `_gated = false` — цель никогда не запирается (authoring только ради
   `SetActiveAction`).
4. `SetActiveAction` ищет объект по `Id` в `ScenarioTargetRegistry` (регистрация в `Awake`). Изначально
   выключенный объект сам не зарегистрируется: на активный родитель — отдельный `ScenarioTargetAuthoring`
   со своим `Id`, `_gated = false` и `_toggleTarget` = выключенный объект; дубль `Id` — предупреждение в консоли (образец `Scenario/KeysHook_Scenario` → `Pickup_Keys`
   в `Apartment`).
- ECS: компоненты `ECS/Components/Scenario/` (`ScenarioTarget`, `ScenarioActive`, `ScenarioLocked`, `ScenarioProgress`;
  однокадровые `ScenarioZoneEntered`, `ScenarioExternalComplete`, `DayFinished` — уборщики в Cleanup).
  `ScenarioGateSystem` стоит сразу после `InteractionRequestSystem` (снимает `InteractionRequest` у неактивной цели),
  `DayScenarioSystem` — после `PickupSystem`, до `ScareRequestSystem` (иначе `ScareAction` теряется).
- Отладка в редакторе: F3 — завершить текущий шаг (с `CompleteActions`), F6 — шаг в консоль.
- Образцы: `Day01` (полный день) и `Day02` (копия с аномалиями) — таблица ниже.

## Объекты шагов дня
Префабы — `Resources/Prefabs/DayObjects/` (`Bed`, `ToothbrushPickup`, `Sink`, `KeyHook`, `Kettle`, `Fridge`,
`Mailbox`, `Diary`, `StairsDown`), сцена `Apartment`, группа `DayObjects`. У каждого корневой `ScenarioTargetAuthoring`
(id: `bed`, `toothbrush`, `sink`, `keys`, `kettle`, `fridge`, `mailbox`, `diary`, `stairs_down`).
- Действие с затемнением: `FadeActionAuthoring` → `FadeActionTrigger` → `FadeActionSystem` вешает на игрока `FadeAction`
  + `InputBlocked`: FadeOut → пик (звук, `_requiredItem` снимается при `_consumeItem`, `_showOnPeak`/`_hideOnPeak`) → Hold →
  FadeIn → `CompleteScenarioStep(_completeStepId)`. Тайминги `<0` = из `ScreenFadeConfig`. Условие шага — `External`
  (`Interact` засчитался бы сразу при нажатии).
- Все `*System` объектов стоят в Simulation до `DayScenarioSystem` (иначе `External` теряется в Cleanup);
  `DoorInteractionSystem` перенесён туда же ради `Fridge`/`Mailbox`.
- Кровать: `BedAuthoring` (`_lieOnStart`, `_spawn`, `_look`, `_wakeStepId`, `_completeStepId` сна). Лёжа: `LyingInBed` +
  `InputBlocked` + `InteractWhenBlocked` (Interact проходит при блокировке), камеру ведёт `CameraCutsceneSystem` в `_look`;
  «встать» — отдельная сущность `BedWake` с подсказкой `ui.interact.get_up`. Поза лёжа — по `BedLook` в `Points`.
- Крючок: `KeyHookAuthoring`, видимость ключей = `_keysVisual`; один Interact — взять, если ключи висят, иначе повесить
  (`_takeStepId`/`_hangStepId`). Дочерний `KeysHookToggle` (`keys_hook`, `_gated=false`) оставляет `SetActiveAction`.
  Входная дверь `Door_Entrance` заперта `Keys_Apartment` (`_requiredItem`).
- Холодильник и почтовый ящик — наследники `DoorAuthoring` (шарнир `DoorPivot`). Холодильник: с `Groceries` в инвентаре
  первое открытие кладёт продукты (`_stockStepId`), иначе мысль «пусто». Письмо — `SetMailboxLetterAction`
  (`TargetId` + ключ мысли) в `StartActions` шага.
- Чайник: `KettleAuthoring`, индикатор — смена материала, выключается сам через `_duration`. Лестница вниз:
  `StepInteractAuthoring` (мысль + `External`). Лестница вверх — прежний `Level/StairsUp` (заперта, мысль).
- Звук: `AudioClip` в authoring, пусто = тишина (`Services/Audio/OneShotAudio`).
- Два спуска по одной лестнице: `FindEpisode` ищет эпизод по id шага, поэтому второй спуск — отдельный объект
  `Level/Landing/StairsShop_Root/Stairs_Shop` (id `stairs_shop`, `_gated=false`, выключен; включается `SetActiveAction
  stairs_shop_toggle` на старте шага). Первый `Stairs_Down` выключается `CompleteActions` шага `stairs_down`.

## День 1 (`Configs/Days/Day01`) — шаги по порядку
Заставка «День N» — `DayIntroSystem`, не шаг. Эпизоды на чёрном (работа, магазин) — часть шагов 7 и 12.
Ключи задач `ui.objective.d1.<метка>`, мысли `ui.thought.d1.<метка>` (+`_remind`), диалоги — `Resources/Dialogues/Thoughts/Day01/D1_<метка>`.
Зоны (префаб `ScenarioZone`, группа `Scenario`): `bathroom`, `hallway`, `block_corridor`.

| # | id шага | Цель (TargetId) | Условие | Примечание |
|---|---|---|---|---|
| 1 | `wake_up` | — | External | `BedWake` через `_wakeStepId`; «проснуться» и «встать» слиты |
| 2 | `to_bathroom` | `bathroom` | EnterZone | |
| 3 | `brush_teeth` | `sink` | External | щётка — `ToothbrushPickup`, `Sink` её тратит |
| 4 | `to_hallway` | `hallway` | EnterZone | |
| 5 | `take_keys` | `keys` | HasItem `Keys_Apartment` | старт: `SetActive keys_hook` |
| 6 | `to_block` | `block_corridor` | EnterZone | входная дверь заперта ключами |
| 7 | `stairs_down` | `stairs_down` | External | эпизод `work` 5 с, 18:40; в конце `Stairs_Down` выключается |
| 8 | `return_home` | `hallway` | EnterZone | |
| 9 | `kettle` | `kettle` | External | |
| 10 | `fridge_check` | `fridge` | Interact | мысль «пусто» |
| 11 | `mailbox` | `mailbox` | External | старт: `SetMailboxLetter` |
| 12 | `stairs_shop` | `stairs_shop` | External | старт: `SetActive stairs_shop_toggle`; эпизод `street` 5 с, 20:15, выдаёт `Groceries` |
| 13 | `return_home2` | `hallway` | EnterZone | |
| 14 | `hang_keys` | `keys` | External | `KeyHook._hangStepId` |
| 15 | `fridge_stock` | `fridge` | External | `FridgeAuthoring._stockStepId`; если холодильник остался открытым — нажать дважды |
| 16 | `diary` | `diary` | External | `DiaryClosedSystem`: дневник закрыт, все страницы дня допечатаны; закрыл раньше — мысль-напоминание шага |
| 17 | `to_bathroom_night` | `bathroom` | EnterZone | старт: `GiveItem Toothbrush` |
| 18 | `brush_teeth` | `sink` | External | |
| 19 | `sleep` | `bed` | External | `BedAuthoring._completeStepId` → `DayFinished` |

День 2 = день 1 + аномалии: письмо `ui.thought.d2.letter` (шаг 11); при `return_home` включается `Anomalies/ChairRoot`
(`anomaly_chair`) + мысль `d2.chair`; скрытый шаг `block_return` (EnterZone `block_corridor`) после `stairs_shop`:
`ScareAction 0.35` + шёпот `ui.thought.d2.whisper`.

## Поток дня и перезагрузка сцены
- Мир: `EcsStartup.Dispose()` зовёт `IEcsWorldProvider.Reset()` (уничтожает мир и обнуляет ссылку); следующий
  `World` создаёт новый. Сцену игры можно перезагружать (`SceneLoaderService`). Authoring в `OnDestroy` проверяет
  `IsAlive`, чтобы не создать мир во время выгрузки. Состояние между сценами живёт только в ProjectContext
  (`IDayProgressService`, инвентарь пересоздаётся с игроком).
- Смена дня: `DayFinished` → `DayFlowSystem` (после `DayScenarioSystem`): `DayFadeOut` → `GameConfigs.FindNextDayScenario`
  (следующий в массиве `_dayScenarios`, порядок массива = порядок дней; сейчас `Day01`, `Day02`)
  → `CurrentDay` → перезагрузка текущей игровой сцены. Следующего нет — `EndScreenView` («Конец», «Начать сначала»
  = день 1 и перезагрузка, «Выйти»). Числа — `DayFlowConfig` (`Resources/Configs/Day/`, в `GameConfigs`).
- Заставка: `DayIntroView` (чёрная, `ui.day.title` с `{0}` = номер дня) + `DayIntroSystem`; идёт только если на день есть
  `DayScenario`; на время заставки игрок `InputBlocked` + `DayIntro`. UI — префаб `Resources/Prefabs/UI/DayFlowUI` в Canvas
  сцены (`DayIntroView`, `EndScreenView`; в `ScreenFade` — `Caption` для подписи времени). Новая игровая сцена без этого
  префаба не стартует (`PlaySceneInstaller`).
- Эпизод на чёрном: `DayStep.Episode` (`DayEpisode`: `Clips`, `Seconds`, `TimeLabel`, `GiveItem`) + `StepInteractAuthoring`
  с `_episodeSpawn` (точка лестницы вниз → `Spawn_Landing`). `StepInteractSystem` вешает `Transitioning` с `Episode`;
  `TransitionSystem`: FadeOut → Episode (звук, подпись, N секунд) → телепорт → Hold → FadeIn →
  `PendingStepComplete` (→ `External` до `DayScenarioSystem`). Звук пока заглушка: `IDayAudio` пишет `[DayAudio]` в консоль.
- Редактор: F7 — завершить день.
