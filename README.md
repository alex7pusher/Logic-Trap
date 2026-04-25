# Logic Trap

Мобильная пазл-игра на Unity.

---

## Архитектура

### Bootstrap и DI

Точка входа — `EntryPoint` (Zenject `SceneContext`). Инициализация разбита на последовательную цепочку `IBootstrapStage`: каждый этап (конфиг приложения → сохранения → Max SDK → AppMetrica → Segmentation → Facebook → Adjust) — отдельный класс, инжектируемый и выполняемый в строгом порядке через фабрику. Это позволяет добавлять и переставлять этапы не трогая остальной код.

### Стейт-машина 

Весь флоу приложения —`StateMachine<TContext>` с async-переходами (`OnEnterAsync` / `OnExitAsync`, `CancellationToken`), тригерным роутингом с опциональным payload и конфигурацией состояний через `StateConfiguration`. Состояния реализуют `IState<TContext>` или `IState<TContext, TPayload>`.

Поверх FSM построен `AppStateController`:

```
LoadingState → LobbyState ↔ GameplayState → LevelResultState → LobbyState
```

Переход между состояниями происходит исключительно через **Mediator**.

### Mediator — шина команд

Реализует паттерн Request/Handler: `IRequest` и `IRequest<TResponse>`. Команды (`PlayLevelCommand`, `RestartLevelCommand`, `GoToLobbyCommand`, `GoToLevelResultCommand`) регистрируются в DI-контейнере и резолвятся через `IServiceProvider`.

### Геймплей

`GameplayController` собирает сцену через фабрики: `GameplayRootFactory` создаёт иерархию (UI, LevelRoot, Camera), `GameplayFactory` инстанциирует уровень из шаблона. Логика укладки фрагментов вынесена в стратегии — `DefaultPlacer`, `TimingPlacer`, `ClickPlacer`, `SwapSortPlacer`, `BasketBallPlacer`, `FlowerShelfPlacer` и другие. `LevelProgressChecker` слушает `OnAllPiecesCorrect` и стреляет `GoToLevelResultCommand` через Mediator.

### Persistence

`UserData` сериализуется в JSON через Newtonsoft.Json (`FilePersistenceHandler`). Хранится: индекс текущего уровня, прогресс подсказок по уровням, счётчики сессий, суммарное время игры, данные сегментации.

### Аналитика

`AnalyticsDispatcher` маршрутизирует события по зарегистрированным адаптерам через `IAnalyticsAdapter` (паттерн Adapter Registry). Добавление нового SDK — один класс, имплементирующий интерфейс, без правок в event-коде. В проекте подключён `AppMetricaAdapter`.

### UI

`IUISystem` управляет стеком экранов и диалогов (`SpawnScreen<T>()`, `SpawnDialog<T>()`). Экраны подгружаются через Addressables, управляют собственными presenter-ами. `SafeArea`-компоненты обрабатывают отступы под нотчи и закругления.

---

## Модули

| Модуль | Роль |
|---|---|
| `AppCore` | Жизненный цикл приложения и точка входа |
| `Bootstrap` | Цепочка инициализации через installer-ы |
| `StateMachine` | Generic async FSM |
| `Mediator` | Request/Handler шина команд |
| `Configs` | Загрузка и провижн ScriptableObject-конфигов |
| `Persistence` | Сохранение и загрузка данных игрока |
| `ApplicationEvents` | События паузы / фокуса / resume |
| `ApplicationVersioning` | Версионирование билда |
| `Analytics.Core` + `Analytics.AppMetrica` | Абстракция аналитики + AppMetrica-адаптер |
| `UISystem` | Стек экранов и диалогов |
| `AudioService` | Воспроизведение звука |
| `InputHandler` / `BackButtonService` | Абстракция платформенного ввода |

