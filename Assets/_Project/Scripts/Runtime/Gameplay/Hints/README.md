# Система подсказок (Hint System)

## 📋 Описание

Система подсказок позволяет игрокам получать визуальные подсказки для прохождения уровней через просмотр rewarded видео-рекламы.

## 🎯 Возможности

- **Множественные подсказки**: Каждый уровень может иметь несколько подсказок
- **Rewarded видео**: Подсказки открываются за просмотр рекламы
- **Прогрессия**: Первое открытие требует просмотр видео, последующие показы - бесплатны
- **Сохранение прогресса**: Открытые подсказки сохраняются между сессиями
- **UI индикация**: Визуальный бадж на кнопке показывает доступность rewarded видео

## 🏗️ Архитектура

### Основные компоненты

#### 1. **HintSystem** 
Менеджер подсказок, управляет логикой открытия и показа.

```csharp
public class HintSystem
{
    public void SetCurrentLevel(string levelId);
    public bool HasHintsForCurrentLevel();
    public bool HasAnyUnlockedHint();
    public async UniTask<bool> TryUnlockNextHint(CancellationToken cancellationToken);
    public Sprite GetCurrentHintSprite();
}
```

#### 2. **HintScreen (UIScreen)**
UI экран для отображения подсказок

#### 3. **HintsConfig (ScriptableObject)**
Конфигурация подсказок для всех уровней

#### 4. **LevelHintProgress**
Модель данных для сохранения прогресса по уровням

### Интеграция

#### GameplayUIController
Управляет кнопкой подсказок на игровом экране:
- Показывает/скрывает кнопку в зависимости от наличия подсказок
- Управляет бэджем rewarded рекламы
- Обрабатывает клик по кнопке

#### GameplayController
Инициализирует систему подсказок при загрузке уровня

## 🔄 Сценарий использования

### Первое использование хинта

1. Игрок видит кнопку хинта с бэджем rewarded рекламы
2. Нажимает на кнопку → проигрывается rewarded видео
3. После видео открывается HintScreen с первой подсказкой
4. Бэдж с кнопки убирается

### Повторное открытие

1. Игрок нажимает на кнопку хинта (без бэджа)
2. Сразу открывается HintScreen с текущей подсказкой

### Апгрейд хинта

1. На HintScreen нажимается кнопка "Upgrade Hint"
2. Проигрывается rewarded видео
3. Изображение заменяется на следующую подсказку
4. Когда подсказки закончатся, кнопка "Upgrade Hint" скрывается

## 📁 Структура файлов

```
Assets/_Project/Scripts/Runtime/
├── Gameplay/
│   └── Hints/
│       ├── HintSystem.cs
│       ├── HintsConfig.cs
│       ├── HintSystemInstaller.cs
│       ├── LevelHintData.cs
│       ├── README.md
│       └── SETUP_CHECKLIST.md
├── PersistentData/
│   ├── UserData.cs (обновлен)
│   └── LevelHintProgress.cs
├── UI/
│   ├── Hints/
│   │   ├── HintScreen.cs
│   │   ├── HintScreenPresenter.cs
│   │   ├── HintScreenFacade.cs
│   │   └── AddressableAutoKeyAttribute.cs
│   └── UiInstaller.cs (обновлен)
├── Gameplay/
│   ├── UI/
│   │   ├── GameplayUI.cs (обновлен)
│   │   └── GameplayUIController.cs (обновлен)
│   └── Management/
│       └── GameplayController.cs (обновлен)
└── Analytics/
    └── Events/
        └── Hints/
            ├── HintUnlockedAnalyticsEvent.cs
            └── HintScreenOpenedAnalyticsEvent.cs
```

## ⚙️ Настройка

### 1. Создание HintsConfig

```
1. Create → SeekAndSort → Hints → Hints Config
2. Добавьте данные для каждого уровня:
   - Level ID (должен совпадать с LevelAsset.Id)
   - Массив спрайтов подсказок (в порядке показа)
```

### 2. Настройка HintSystemInstaller

```
1. Create → Installers → Hint System Installer
2. Присвойте созданный HintsConfig
3. Добавьте installer в ProjectInstaller
```

### 3. Создание HintScreen префаба

```
1. Создайте UI Canvas с HintScreen компонентом
2. Добавьте UI элементы:
   - Image для отображения хинта (_hintImage)
   - Button для закрытия (_closeButton)
   - Button для апгрейда (_upgradeHintButton)
   - GameObject контейнер кнопки (_upgradeHintButtonObject)
   - GameObject иконка rewarded (_rewardedAdIcon)
3. Присвойте все ссылки в инспекторе
4. Добавьте в Addressables с ключом "Hint Screen"
```

### 4. Обновление GameplayUI префаба

```
1. Добавьте кнопку для хинтов (_hintButton)
2. Добавьте GameObject для бэджа rewarded (_hintRewardedBadge)
3. Присвойте ссылки в GameplayUI компоненте
```

## 🧪 Тестирование

Используйте чеклист в SETUP_CHECKLIST.md для проверки всех аспектов системы.

## 🎨 Кастомизация

### Настройка placement для рекламы

В `HintSystem.cs` измените константу:
```csharp
private const string HINT_AD_PLACEMENT = "hint_unlock";
```

### Добавление аналитики

События уже подготовлены:
- `HintUnlockedAnalyticsEvent` - когда хинт разблокирован
- `HintScreenOpenedAnalyticsEvent` - когда открыт экран хинтов

Добавьте их отправку в нужные места.

## 🐛 Частые проблемы

### Кнопка хинта не появляется
- Проверьте, что Level ID в HintsConfig совпадает с LevelAsset.Id
- Убедитесь, что у уровня есть подсказки в конфиге

### Rewarded видео не показывается
- Проверьте инициализацию IRewardedAd
- Убедитесь, что реклама загружена (IsReady = true)

### Прогресс не сохраняется
- Проверьте, что UserData.Save() вызывается после SaveHintProgress()
- Убедитесь, что LevelHintProgress правильно сериализуется

### HintScreen не открывается
- Проверьте, что префаб добавлен в Addressables
- Убедитесь, что ключ точно "Hint Screen"
- Проверьте, что HintScreenFacade и HintScreenPresenter зарегистрированы в UiInstaller

## 📞 Дополнительная информация

Для вопросов и предложений обращайтесь к разработчику системы.

