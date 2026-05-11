# Skyline Knockout

**Skyline Knockout** - 2D arena-platformer игра на Unity для WebGL и мобильных устройств. Игрок сражается на платформенной арене, стреляет, использует бомбу и пытается выбить противников с карты.

Проект подготовлен под публикацию на **Яндекс Играх** как WebGL-игра.

## Возможности

- Кампания из 3 волн:
  - волна 1: 1 бот;
  - волна 2: 2 бота;
  - волна 3: 3 бота.
- HP, жизни, урон от выстрелов, knockback, respawn.
- Боты не наносят урон друг другу.
- Drop-through платформы: можно спрыгивать вниз через часть платформ.
- Подписи над персонажами: `ИГРОК`, `БОТ 1`, `БОТ 2`, `БОТ 3`.
- Отдельные шкалы HP для каждого активного бота.
- Финальный экран с кнопками:
  - начать заново;
  - вернуться в меню;
  - продолжить за rewarded-рекламу после поражения.
- Главное меню и магазин оружия оформлены с использованием SlimUI.
- На компьютере touch-controls скрываются, на мобильных устройствах отображаются.

## Оружие и валюта

В игре есть внутриигровая валюта - монеты.

- Пистолет: открыт сразу, цена 0.
- Дробовик: 100 монет.
- Бластер: 300 монет.
- За полное прохождение кампании начисляется 100 монет.

Прогресс магазина сохраняется через `PlayerPrefs`.

## Управление

### Компьютер и Unity Editor

- `A/D` или стрелки: движение.
- `W`, `Space` или стрелка вверх: прыжок.
- `S/Down + Space/W`: спрыгнуть через платформу.
- `Enter` или левая кнопка мыши: стрелять.
- `B` или `Left Shift`: бомба.

### Мобильное управление

- Левый joystick: движение.
- `ПРЫЖОК`: прыжок.
- Joystick вниз + `ПРЫЖОК`: спрыгнуть через платформу.
- `СТРЕЛЬБА`: удерживать для стрельбы.
- `БОМБА`: взрыв рядом с игроком.

## Основные файлы

- `Assets/Scenes/SampleScene.unity` - основная сцена.
- `Assets/Scripts/GameManager.cs` - кампания, волны, победа/поражение, награда монетами, HUD.
- `Assets/Scripts/CharacterController2D.cs` - движение, прыжок, стрельба, drop-through, бомба.
- `Assets/Scripts/HealthLivesController.cs` - HP, жизни, смерть, respawn.
- `Assets/Scripts/BotController.cs` - поведение ботов.
- `Assets/Scripts/WeaponSelector.cs` - магазин оружия, цены, покупка, выбор.
- `Assets/Scripts/MobileControlsVisibility.cs` - скрытие мобильного управления на компьютере.
- `Assets/Scripts/YandexGamesService.cs` - Unity API для рекламы Яндекс Игр.
- `Assets/Plugins/WebGL/YandexGamesBridge.jslib` - JavaScript bridge к Yandex Games SDK.
- `Assets/WebGLTemplates/YandexGames/index.html` - WebGL template для Яндекс Игр.

## Ассеты

Используются:

- SlimUI Modern Menu 1 - UI-пакет из Unity Asset Store.
- Kenney Platformer Art Complete Pack - платформенные ассеты.

Лицензия Kenney находится здесь:

`Assets/ThirdParty/Kenney/LICENSE.txt`

## Сборка WebGL для Яндекс Игр

1. Открой проект в Unity.
2. Открой `File -> Build Profiles` или `File -> Build Settings`.
3. Выбери платформу `WebGL`.
4. Нажми `Switch Platform`, если WebGL ещё не активен.
5. Убедись, что в `Scenes In Build` добавлена сцена:

   `Assets/Scenes/SampleScene.unity`

6. В `Player Settings` проверь:
   - `Product Name`: `Skyline Knockout`;
   - ориентация: landscape;
   - WebGL template: `YandexGames`.
7. Нажми `Build`.
8. Выбери папку, например:

   `Builds/YandexGames`

9. После сборки заархивируй содержимое папки сборки в `.zip`.

Важно: `index.html` должен лежать в корне архива, без лишней вложенной папки.

## Публикация на Яндекс Играх

1. Открой Yandex Games Console.
2. Создай новый draft игры.
3. Заполни карточку игры:
   - название;
   - описание;
   - жанр;
   - язык;
   - возрастной рейтинг;
   - иконки;
   - скриншоты.
4. Загрузи `.zip` WebGL-сборки.
5. Включи монетизацию и рекламные блоки.
6. Проверь игру в draft-режиме.
7. Отправь игру на модерацию.

Полезные ссылки:

- https://yandex.com/dev/games/doc/en/console/add-new-game
- https://yandex.com/dev/games/doc/en/sdk
- https://yandex.com/dev/games/doc/en/sdk/sdk-adv
- https://docs.unity3d.com/Manual/webgl-building.html

## Реклама

В проекте уже есть вызовы рекламы Яндекс Игр:

- fullscreen-реклама на логических паузах;
- rewarded-реклама за продолжение после поражения;
- sticky/banner-реклама в меню и на финальном экране.

Реклама скрывается во время активного боя.

## Проверки перед релизом

- Игра запускается из главного меню.
- Магазин оружия работает.
- Монеты начисляются после полного прохождения.
- После победы можно вернуться в меню и купить новое оружие.
- На компьютере мобильное управление скрыто.
- На телефоне мобильное управление отображается.
- В Unity Console нет ошибок.

## Отчёт

Word-отчёт по проекту находится здесь:

`Docs/Skyline_Knockout_Project_Report.docx`
