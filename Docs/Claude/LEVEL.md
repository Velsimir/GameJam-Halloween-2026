# Уровень Apartment: блок-аут, модель, заглушки

- Блок-аут игрового уровня — сцена `Apartment.unity` (основная, дневной цикл; `PlayRoom` — тестовая).
  Иерархия: `Level/{Apartment/{Hall,Kitchen,Bathroom,Hallway},BlockCorridor,Landing}`, рядом `Lights`
  (тёплые в квартире, холодные с `LightFlicker` в коридоре и на площадке) и `Points` (пустые Transform
  для задачи 13: `Spawn_Bed`, `BedLook`, `Sink`, `ToothbrushSpot`, `KeysHook`, `Kettle`, `Fridge`,
  `Diary`, `Mailbox`, `StairsDown`, `StairsUp`, `Spawn_Landing`). Материалы — `Resources/Materials/Blockout/`
  (PSX Lit, серые оттенки по зонам). Размеры: коридор блока 34 × 4 м, квартира ≈ 8,7 × 7,5 м, потолок 2,7 м;
  проёмы под проходимые двери — 1,3 м (капсула игрока диаметром 1 м).
- Модель квартиры: `Resources/3D/комната.fbx` (+ `дверь.fbx`, пока не используется) стоит в `Level/RoomModel`
  (позиция 16.14, −0.25, 4.915, поворот Y 180; верх пола FBX = y 0.25). Квартира ≈ 12 × 11,6 м, потолок 4 м,
  потолок — куб `Level/Ceiling_Room`, окна — квады `Level/Windows`. Материалы — `Art/Materials/Room/` (PSX Lit,
  подмена через Remapped Materials импортёра; текстуры Point, без мипов). Коллайдеры — BoxCollider на узлах
  экземпляра. Старый блок-аут квартиры выключен: `Level/Blockout_Old/{Hall,Kitchen,Bathroom,Hallway}`.
  Коридор блока подогнан: `Wall_Top_2…6` перекроены под вход (13.4–14.9 м), `NeighborDoor_N2` сдвинут на x = 7.1.
  Планировка в мировых координатах: ванная x 15.8–20, z 0.4–5.5; прихожая x 12.3–15.8; кухня x 14.1–20, z 5.5–11.5;
  гостиная (диван-кровать) x 8.2–14.1. Лампы подняты на y 3.6. Старые стубы-копии префабов — `Art/StubBackup/`,
  бэкап сцены — `Scenes/Apartment_Blockout_Backup.unity`.
- Заменены моделью (узел FBX выключен в `RoomModel`, визуал в префабе): `Door_Entrance` (`ВхДверь`, ModelVisual в сцене),
  `Bed` (`Диван`, это диван-кровать), `Sink` (`Раковина`), `Kettle` (`Чайник`, индикатор — куб-заглушка),
  `KeyHook` (`Миска` + `Ключ`, теперь столик в прихожей, не крючок), `MisplacedChair` (`Табуретка`).
  Остались заглушками: межкомнатные двери (`Door_Bathroom`, `Door_HallToHallway`, масштаб 1,5 × 1,19), `Fridge`
  (в FBX нет отдельной дверцы), `ToothbrushPickup` (щётка слита со стаканом), `Diary`, `Mailbox`, `LightSwitch_*`,
  все `NeighborDoor_*`/`Peephole`, `BlockDoor_Locked`, лестницы, коридор блока и площадка.
  Как заменить оставшиеся: по правилу ниже; в префабе визуал со смещением `node.localPosition − pivot`,
  экземпляр в сцене ставить с поворотом Y 180 (как `RoomModel`).
- Префабы-заглушки интерактива — `Resources/Prefabs/Level/` (`Door`, `NeighborDoor`, `StairsDown`,
  `StairsUp`). Правило: корень = только логика (коллайдер + authoring, `_pivot` двери = корень),
  дочерний `Visual` = кубы без логики и коллайдеров. `OutlineRefs` (`_outlineRefs`) ссылается на
  `MeshRenderer` внутри `Visual`; `Default`/`WithOutline` — материалы этого рендерера (+ `Outline.mat`).
- Замена заглушки на модель: открыть префаб → удалить дочерние кубы `Visual` (или весь `Visual`) →
  положить модель под корень с тем же именем `Visual`, сохранив нулевой локальный Transform корня и
  положение петли (у `Door` корень стоит в петле, полотно смещено по +X) → у authoring на корне
  назначить `OutlineRefs.MeshRenderer` на `MeshRenderer` модели (главная деталь, которая подсвечивается),
  `Default` = материалы этого рендерера, `WithOutline` = те же материалы + `Resources/Shaders/Outline/Materials/Outline.mat`
  → подогнать `BoxCollider` корня под модель. Размер/позицию правят на префабе, не на экземплярах в сцене.
- Новые проходимые проёмы — не уже 1,3 м. Тексты мыслей в блок-ауте помечены `TODO:` в `Localization.csv`
  (ключи `ui.thought.neighbor_door`, `stairs_up_closed`, `stairs_down`, `block_door_locked`); после
  правки CSV строки в таблицу `Main` подтягиваются через окно Typecraft (синхронизация таблицы).
