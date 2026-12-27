# Механики (справка)

Зоны, мысли, страх, скример, звук, предметы, переходы, аномалии, двери, глазок.

- Механики с интеракцией (зоны-триггеры, интерактивные объекты) ставятся прямо в сцену `PlayRoom`
  тестовыми экземплярами, с подписью сверху (3D `TextMeshPro` над объектом): какая механика
  воспроизводится в этой зоне или у этого объекта. Подпись отладочная, не игровой текст — ключ
  Typecraft ей не нужен.
- Структура такой зоны — префаб в `Resources/Prefabs/Zones/`: корень = только логика (триггер-
  `BoxCollider` + authoring), дочерний `Visual` (куб без коллайдера) и `Label` (3D-текст). Размер
  зоны — `BoxCollider.size` корня и масштаб `Visual` вместе. Образцы: `FearZone` (серый, «Триггер
  зона страха») и `ScareZone` (красноватый, «Триггер зона скримера», `ScareZoneAuthoring` создаёт
  `ScareRequest` при каждом входе игрока), `ThoughtZone` (синеватый, «Триггер зона мысли»).
- Подпись зоны (`Label`): всегда с `LabelBillboard` (`Scripts/Views/`, разворот лицом к камере игрока,
  вертикаль мира сохраняется) и общим материалом `Resources/Materials/LabelOutline.mat` (чёрный
  контур); стиль — жирный, белый, размер 8. Новые зоны делать от этого префаба-образца.
- Мысли игрока (субтитры внизу экрана): монолог = `DialogueAsset` Typecraft (`LineNode`,
  `Advance = AfterText`, `Seconds`) в `Resources/Dialogues/Thoughts/`. Запрос из кода —
  `world.RequestThought(asset | key, interrupt)` (`ECS/Extensions/`), создаёт однокадровую
  `ThoughtRequest`; уборщик один — `ClearThoughtRequestSystem`. `ThoughtPlaybackSystem` держит
  очередь поверх `DialoguePlayer` (без `interrupt` — в очередь, с ним — обрыв и очистка очереди;
  тот же диалог, что уже играет, перезапускается). Вывод — `ThoughtPresenter` (fade) на объекте
  `Subtitles` внизу Canvas, `DialoguePlayer` биндится в `PlaySceneInstaller`. Зона —
  `ThoughtTriggerAuthoring` (диалог, «один раз», «Interrupt»). `HideAfter` presenter-а должен быть
  меньше `Seconds` в нодах на длительность fade-out.
- Страх: `FearFactor` на игроке ведут `FearZoneContactSystem` + `FearFactorSystem` (зоны
  `FearZoneAuthoring`, побеждает максимальный `Target`) и `ScareRequestSystem`. Пугать из кода —
  создать сущность с `ScareRequest { Strength }`; уборщик один — `ClearScareRequestSystem`.
  Числа — `FearConfig` (`Resources/Configs/Fear/`). В редакторе F2 = полный скример в три фазы без кулдауна, Shift+F2 = он же через
  бюджет, F1 = блокировка ввода.
- Скример в три фазы: `ScareRequest { Prepare = true }` → `ScareSequenceSystem` вешает на игрока `ScareSequence`: тишина
  (снапшот `ScareSilence`, группа `World` = Music+Ambience −40 дБ) → удар (новый `ScareRequest` с `IgnoreBudget`, тряска/FOV,
  стинг, снапшот `ScareTail`: `World` −14 дБ, Lowpass на SFX 900 Гц, сердцебиение) → `Normal`. Звук и снапшоты —
  `ScareAudioSystem` по однокадровому `ScarePhaseChanged`. Тайминги — `FearConfig` (Scare phases), снапшоты/стинг/сердцебиение —
  `AudioConfig` (Scare). Громкость шин через `SetBusVolume` перекрывает снапшоты на exposed-параметрах — поэтому снапшоты
  двигают только `World` и Lowpass. Опции `_prepare`/`_ignoreCooldown` — у `ScareAction` и `ScareZoneAuthoring`.
- Бюджет пугалок: `ScareBudgetSystem` (до `ScareSequenceSystem` и `ScareRequestSystem`) держит кулдаун `FearConfig._scareCooldown`;
  запрос в кулдауне получает `ScareSuppressed` и по `_cooldownMode` становится `FalseAlarmRequest` (тихий 3D-звук
  `AudioConfig._falseAlarm` за спиной, `FalseAlarmAudioSystem`) или отбрасывается. Несколько запросов в одном кадре — один скример.
- Звук за спиной: режим `BehindCamera` у `AmbientEmitterProfile` (конус `_coneAngle` за камерой, дистанция Distance Min/Max,
  `_verticalScale`); позиция — `AudioPlacement.BehindView`. Случайные ложные тревоги — `Emitter_FalseAlarm` (с дня 2) на
  `Audio/Emitter_FalseAlarm` в квартире `Apartment`.
- Эхо шагов: зона `FootstepEchoZoneAuthoring` (префаб `Resources/Prefabs/Zones/FootstepEchoZone`, в `Apartment` —
  `Audio/FootstepEcho_BlockCorridor`) → `FootstepEchoSystem` по `FootstepEvent` ставит `FootstepEchoPending` с задержкой, после
  остановки — с шансом один лишний шаг; `FootstepEchoAudioSystem` играет `Footstep_Echo` (3D) позади игрока. Числа — `AudioConfig`
  (Footstep echo).
- Источники страха складываются в `FearZoneContact.Target` (накопитель): `FearZoneContactSystem` пишет максимум зон, затем
  `FearSourceSystem` прибавляет взвешенные источники (темнота по `Illumination`, взгляд на активную аномалию `AnomalyGaze`, спина к
  открытой двери/`FearOpeningAuthoring` в темноте дольше N с `ExposedBack`), `FearFactorSystem` клампит в 0–1. Освещённость —
  `PlayerIlluminationSystem` (ближайшие включённые `Light`: intensity, range, конус спота, стена = доля света; без GPU). Спад быстрее:
  `SafeZoneAuthoring` (bounds коллайдера, не триггер-события; префаб `Resources/Prefabs/Zones/SafeZone`, в `Apartment` — `Fear/SafeZone_Kitchen`,
  `Fear/SafeZone_Bed`), светло (`_litThreshold`), лёжа в кровати → `FearZoneContact.DecayMultiplier`. Все веса и пороги — `FearConfig`.
- Последствия страха (`FearEffectsSystem` → `FearEffects` на игроке, пороги и кривые в `FearConfig`): инерция взгляда (`LookInertia`),
  множитель скорости ходьбы, «дрожь рук» — `InteractTremorSystem` (сразу после `InteractionRequestSystem`) снимает `InteractionRequest`
  и требует удержания E, кольцо `HoldRing` у прицела (`InteractionPromptView._holdRing`); глазок, `BedWake` и `ScenarioLocked` без удержания.
  Мысль из ключа K при страхе выше порога заменяется на `K_fear`, если такой ключ есть в таблице (`ThoughtFearVariantSystem`, перед
  `ThoughtPlaybackSystem`). В редакторе F9 — страх на максимум, F10 — состояние страха в консоль.
- Выключатели: `LightSwitchAuthoring` (`_lights`, `_clickSound`, подсказки `ui.interact.light_on/off`) → `LightSwitchSystem`; префаб
  `Resources/Prefabs/Level/LightSwitch`, в `Apartment` — `LightSwitch_<Комната>` у входов. Лампы квартиры несут выключенный `LightFlicker`
  с `_anomalyReactive` — `AnomalyLightFlickerSystem` включает мигание, пока активная аномалия ближе `AtmosphereConfig._anomalyFlickerRadius`.
- Напряжённость дня: `DayScenario._tension` (Day01 0.1, Day02 0.4) → `AtmosphereConfig` (`Resources/Configs/Atmosphere/`): базовый вес
  `VhsBoost.SetBaseline` (Volume `RetroFX_VHS_Heavy`, в `Apartment` добавлен), скорость/глубина/провалы `LightFlicker`, множитель интервала
  `AmbientEmitter`, множитель шанса лишнего шага эха. Применяется при старте сцены (`DayTensionApplySystem`, конструкторы систем).
- Предметы и замки: `ItemDefinition` (SO, `Resources/Configs/Items/`) — только данные; подбор —
  `PickupAuthoring` (`Pickup { Item }`) → `PickupSystem` кладёт предмет в `Inventory` игрока (список
  создаёт `IEcsAutoReset`), просит мысль и вешает `PickedUp`; `PickupViewSystem` выключает объект и
  удаляет сущность. Проверка из любой механики — `world.HasItem(item)` (`EcsWorldInventoryExtensions`).
  Замок двери — `RequiredItem` в `DoorAuthoring` → `Locked`; без ключа мысль + `DoorRattle`
  (дёргание, числа в authoring), с ключом `Locked` снимается и дверь открывается. Образцы в `PlayRoom`:
  `KeyTable`/`Pickup_Key`, `Door_Locked`.
- Переходы между локациями: `TransitionDoorAuthoring` (`_spawnPoint` — позиция и направление взгляда,
  опционально `_requiredItem` → `Locked`, `_enterThoughtKey`) → `TransitionDoorInteractionSystem` вешает на игрока
  `Transitioning` + `InputBlocked`; `TransitionSystem` ведёт FadeOut → телепорт (CharacterController
  выключается на время переноса) → Hold → FadeIn через `ScreenFadeView` (чёрная `CanvasGroup` `ScreenFade`,
  последняя на Canvas). Тайминги — `ScreenFadeConfig` (`Resources/Configs/Transition/`). Во время перехода
  курсор остаётся захваченным (`CursorLockSystem`). Образцы в `PlayRoom`: `TransitionDoor_ToCorridor` (заперта
  ключом), `TransitionDoor_ToRoom`, коридор `Corridor` в точке (0, 0, -60).
- Аномалии «по взгляду»: `AnomalyAuthoring` (`_target`, `_thoughtKey`, дистанция, угол) → `AnomalySightSystem` даёт мысль один раз,
  когда цель активна, в конусе взгляда и без стены между головой и целью. Образец: `Anomalies/ChairRoot` (`ui.thought.d2.chair`).
  Проверка взгляда общая — `LineOfSight.CanSee` (`ECS/Extensions/`).
- Изменение вне взгляда: `UnseenChangeAuthoring` (`_target`, `_unseenSeconds`, дистанция/угол, `_requireSeenFirst`, `_repeat` +
  `_alternate`, `_activeTargetId` — только пока цель шага с этим Id `ScenarioActive`) → `UnseenChangeSystem` (цель не видна N с;
  `InputBlocked` = не видна) → `UnseenChangeTriggered` → `UnseenChangeApplySystem`: включить/выключить объект, переставить в
  Transform-позу, свет, приоткрыть закрытую `DoorAuthoring` на `_doorAngle`, звук. Старт по `SetActiveAction` — authoring на
  выключенном объекте под `ScenarioTargetAuthoring` (`_gated=false`). Тесты в `PlayRoom`: `UnseenTest_Swap`, `UnseenTest_Light`;
  в `Apartment` — `Anomalies/UnseenDoorRoot` (id `unseen_bathroom_door`, приоткрывает `Door_Bathroom` на 28°), выключен.
- Рейкаст интеракции (`InteractionRaycastSystem`) отсекает цель, если между головой и точкой попадания есть чужой не-триггерный коллайдер.
- Двери закрываются сами, когда `ScreenFadeView.Alpha` доходит до 1 (`DoorCloseOnFadeSystem`).
- Запереть дверь (обычная `DoorAuthoring`): `_lockItem` + `_lockStepId` → `LockableDoor`; пока цель двери `ScenarioActive`, E на закрытой двери
  вешает `Locked` и завершает шаг (`External`).
- Входная дверь `Door_Entrance` — двусторонний `TransitionDoorAuthoring` (`_spawnPoint` = `Points/Spawn_EntranceOutside`,
  `_backSpawnPoint` = `Points/Spawn_EntranceInside`; игрок попадает на сторону, противоположную той, где стоит, сторона — по плоскости
  корня двери). Полотно — только переход, заперто `Keys_Apartment`. Обе точки спавна стоят внутри зон `hallway`/`block_corridor`.
- Точка «Запереть»: `DoorLockPointAuthoring` (`_door`, `_lockItem`, `_completeStepId`) + `ScenarioTargetAuthoring` на том же объекте;
  коллайдер включён, только пока цель `ScenarioActive` (`DoorLockPointAvailabilitySystem`), E → `Locked` на двери + `External`
  (`DoorLockPointSystem`, Simulation до `DayScenarioSystem`). Образец: `Hallway/Door_Entrance_LockPoint` (`entrance_door`, шаг `lock_door`).
- Глазок: префаб `Resources/Prefabs/Level/Peephole` (корень = коллайдер + `PeepholeAuthoring`, `Visual`, `ViewCamera` — выключенная
  камера по ту сторону двери, local +Z = куда смотрим). E → `PeepholeViewing` + `InputBlocked`; мышь поворачивает камеру в пределах,
  выход E/Esc (`PeepholeViewSystem` стоит до `PeepholeInteractionSystem`, иначе нажатие входа сразу выводит). `PeepholeCameraSystem`
  включает камеру и глобальный Volume (LensDistortion + круглая Vignette, создаётся в рантайме). Числа — `PeepholeConfig`
  (`Resources/Configs/Peephole/`). Экземпляры: `Hallway/Peephole_Entrance`, `Peephole` в `NeighborDoor` (дверь смотрит в коридор
  локальным −Z, южный ряд повёрнут на 180°). За соседской дверью — `Interior` (тёмная коробка) и выключенный `Silhouette`;
  `ScenarioTargetAuthoring` на `Interior` (`_gated=false`, `_toggleTarget=Silhouette`, id `silhouette_n1…n4`, `silhouette_s1…s5`,
  `silhouette_block` у `Landing/BlockDoor_Locked`) — включать шагом через `SetActiveAction`.
- Межкомнатные двери: короткое E — открыть/закрыть, удержание дольше `DoorConfig.HoldThreshold` медленно приоткрывает (`CreepSpeed`),
  отпустил — угол остаётся; короткое E на приоткрытой — закрыть (`DoorHoldSystem`, `DoorCreepable`). Отключается `_holdToCreep`;
  у `FridgeAuthoring`/`MailboxAuthoring` и дверей с `LockableDoor` выключено. Числа — `Resources/Configs/Doors/DoorConfig`.
- Дистанция взаимодействия — `PlayerConfig._interactionDistance` = 2.5 м.
- Зубная щётка — держатель `ToothbrushPickup` на `KeyHookAuthoring` (`take_brush`/`return_brush`, цель `toothbrush`); `Sink` щётку не тратит.
  Утром и вечером: взять → `brush_teeth` → положить.
- Вставание с кровати: `CameraCutsceneSystem` по `LyingInBed.Progress` — приподнялся → поворот → вертикаль; числа в `BedAuthoring`.
- Звук: `IAudioService` (ProjectContext, `Services/Audio/`) — единственная точка воспроизведения (`Play`/`PlayAt`/`PlayOn`, пул, loop с fade, `SoundHandle.Stop`);
  микшер `Resources/AudioMixer.mixer` (Music/Ambience/SFX/Voice/UI, exposed `<Группа>Volume`, громкость — `SetBusVolume`). Новый звук: ассет `SoundDefinition`
  (меню `Configs/Audio/Sound`, `Resources/Configs/Audio/Sounds/`: клипы, группа, громкость/pitch-разброс, loop, 3D) → добавить в `SoundLibrary`; поля `SoundDefinition` — в authoring/конфигах
  (`Day*` эпизод/`SoundAction`, `DoorAuthoring`, `KettleAuthoring`, `FadeActionAuthoring`, `DiaryView`), числа шагов/дыхания/будильника по дням — `AudioConfig`, случайные 3D-звуки в зоне — `AmbientEmitterProfile` + `AmbientEmitterAuthoring` (группа `Audio` в `Apartment`).
