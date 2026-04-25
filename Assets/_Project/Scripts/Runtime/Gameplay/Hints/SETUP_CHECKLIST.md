# Чеклист настройки системы подсказок

## ✅ Checklist для настройки

### 1. Создание конфигов
- [ ] Создан HintsConfig ScriptableObject
- [ ] Добавлены хинты для всех уровней с подсказками
- [ ] Level ID в HintsConfig совпадает с ID в LevelAsset
- [ ] Все спрайты подсказок добавлены

### 2. Zenject Setup
- [ ] Создан HintSystemInstaller ScriptableObject
- [ ] HintsConfig присвоен в HintSystemInstaller
- [ ] HintSystemInstaller добавлен в ProjectInstaller

### 3. UI Setup - HintScreen
- [ ] Создан префаб HintScreen
- [ ] Добавлен компонент HintScreen
- [ ] Настроены все UI элементы:
  - [ ] Hint Image
  - [ ] Close Button
  - [ ] Upgrade Hint Button
  - [ ] Upgrade Hint Button Object
  - [ ] Rewarded Ad Icon
- [ ] Префаб добавлен в Addressables с ключом "Hint Screen"

### 4. UI Setup - GameplayUI
- [ ] Добавлена кнопка Hint Button в GameplayUI
- [ ] Добавлен GameObject для Hint Rewarded Badge
- [ ] Hint Button присвоена в поле в GameplayUI
- [ ] Hint Rewarded Badge присвоен в поле в GameplayUI

### 5. Тестирование
- [ ] Кнопка хинта появляется на уровнях с подсказками
- [ ] При первом нажатии проигрывается rewarded видео
- [ ] После видео открывается HintScreen
- [ ] Бадж rewarded исчезает после первого просмотра
- [ ] При повторном нажатии экран открывается без видео
- [ ] Кнопка "Upgrade Hint" работает корректно
- [ ] После просмотра всех хинтов кнопка "Upgrade Hint" исчезает
- [ ] Прогресс хинтов сохраняется при перезапуске игры
- [ ] На новом уровне состояние хинтов сбрасывается

## 🚨 Важные замечания

1. **Level ID**: Убедитесь, что ID в HintsConfig точно совпадает с gameObject.name в LevelAsset
2. **Addressables**: Ключ "Hint Screen" должен быть точно таким же
3. **Rewarded Ads**: Убедитесь, что система рекламы инициализирована до использования хинтов
4. **Спрайты**: Порядок спрайтов в массиве определяет порядок показа подсказок

## 📝 Дополнительные шаги (опционально)

- [ ] Настроить аналитику для событий хинтов
- [ ] Добавить звуковые эффекты при открытии хинтов
- [ ] Настроить анимации для HintScreen
- [ ] Добавить визуальные эффекты для кнопки хинта

