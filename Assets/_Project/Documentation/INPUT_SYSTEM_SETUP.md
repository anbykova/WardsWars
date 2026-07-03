# Input System и Networking Setup Guide

## Input System Конфигурация

### ✓ Выполнено

1. **Packages установлены:**
   - ✓ com.unity.inputsystem 1.8.0
   - ✓ com.unity.netcode.gameobjects 1.10.0
   - ✓ com.unity.transport 1.4.1
   - ✓ com.unity.services.relay 1.0.5
   - ✓ com.unity.services.lobby 1.1.2
   - ✓ com.unity.services.authentication 2.7.4
   - ✓ com.unity.2d.tilemap.extras 4.1.1
   - ✓ com.unity.cinemachine 3.1.1

2. **Active Input Handling:**
   - Установлено на "Both" (поддерживает как старый Input Manager, так и новую Input System)
   - Конфигурируется в ProjectSetupEditor.cs при запуске Tools > Project Setup > Run

3. **InputActions.inputactions:**
   - Расположение: `Assets/_Project/Input/InputActions.inputactions`
   - Содержит Player action map с 11 actions:
     - **Movement:** Move (WASD -> Vector2)
     - **Spells:** Lumos (L), Protego (P), Stupefy (S), Leviosa (V)
     - **Actions:** Interact (E), Throw (G)
     - **QTE:** QTE_Up (↑), QTE_Down (↓), QTE_Left (←), QTE_Right (→)

### Использование InputActions

#### Option 1: Через InputManager (рекомендуется)

```csharp
public class PlayerController : MonoBehaviour
{
    private void Update()
    {
        // Получить вектор движения
        Vector2 moveInput = InputManager.Instance.GetMovement();
        
        // Проверить нажатия кнопок
        if (InputManager.Instance.IsInteractPressed())
        {
            // Handle interaction
        }
        
        if (InputManager.Instance.IsLumosPressed())
        {
            // Cast Lumos spell
        }
    }
}
```

#### Option 2: Прямой доступ к InputActions

```csharp
public class PlayerController : MonoBehaviour
{
    private InputActions _inputActions;

    private void OnEnable()
    {
        _inputActions = new InputActions();
        _inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        _inputActions.Player.Disable();
    }

    private void Update()
    {
        Vector2 moveInput = _inputActions.Player.Move.ReadValue<Vector2>();
    }
}
```

### Генерация C# Wrapper

Unity автоматически генерирует C# класс из InputActions.inputactions файла:
- Класс: `InputActions`
- Namespace: (Global)
- Расположение: `Assets/_Project/Input/InputActions.cs` (автогенерируемый)

**Важно:** После изменения InputActions.inputactions файла в Unity Editor:
1. Откройте Input Actions asset в Inspector
2. Нажмите "Save Asset" или просто сохраните файл
3. Unity автоматически пересгенерирует C# класс

### Ввод Keybindings

InputActions.inputactions содержит стандартные Keyboard bindings:
- **Move:** WASD (W, A, S, D)
- **Interact:** E
- **Throw:** G
- **Lumos:** L
- **Protego:** P
- **Stupefy:** S
- **Leviosa:** V
- **QTE:** Arrow Keys (↑↓←→)

Для модификации keybindings:
1. Откройте `Assets/_Project/Input/InputActions.inputactions` в Unity Editor
2. Кликните на binding в Input Actions window
3. Измените нужный ключ через UI

---

## External Tools Конфигурация

### Настройка Script Editor

В Unity Editor:
1. **Автоматическая настройка:**
   ```
   Tools > Project Setup > Configure External Script Editor
   ```
   Скрипт попытается найти и настроить:
   - Visual Studio Code (приоритет)
   - Cursor (альтернатива)

2. **Ручная настройка:**
   - Откройте Unity Preferences: `Tools > Project Setup > Open Preferences`
   - Перейдите в **External Tools**
   - Выберите Script Editor:
     - **Visual Studio Code:** `/Applications/Visual Studio Code.app/Contents/Resources/app/bin/code`
     - **Cursor:** `/Applications/Cursor.app/Contents/Resources/app/bin/cursor`

### Проверка Setup

После конфигурации:
```
✓ Двойной клик на .cs файл откроет выбранный редактор
✓ IntelliSense/Autocomplete работают
```

---

## Firewall и Network Permissions (macOS)

### Проблема

При включенном macOS Firewall, сетевые запросы из Unity Editor и тестовых builds могут быть заблокированы.

### Решение

#### Для Unity Editor

1. Откройте **System Settings > General > Security & Privacy > Firewall Options**
2. Нажмите 🔒 (замок внизу) чтобы разблокировать изменения
3. Нажмите кнопку **"+"** (Add an app)
4. Выберите **Unity.app**
   - Путь обычно: `/Applications/Unity/Hub/Editor/{VERSION}/Unity.app`
   - Или в Unity Hub: Applications > Unity (правый клик) > Show in Finder
5. Нажмите **"Add"** и убедитесь что Unity есть в списке разрешённых приложений
6. Нажмите 🔒 чтобы заблокировать изменения

#### Для Standalone Builds

После сборки приложения на macOS:
1. Запустите собранное .app
2. macOS покажет диалог запроса доступа к сети
3. Нажмите **"Allow"** чтобы разрешить входящие подключения
4. Приложение будет автоматически добавлено в Firewall исключения

#### Для Сетевых Тестов

При запуске сетевых тестов (Netcode):
1. Убедитесь что Unity.app разрешён в Firewall (см. выше)
2. Если появляется диалог при запуске теста - нажмите **"Allow"**
3. Проверьте консоль на наличие сетевых ошибок

### Диагностика

Если всё ещё есть проблемы с сетью:

```bash
# Проверить Firewall статус
sudo pfctl -s all

# Временно отключить Firewall для отладки (НЕ для production):
sudo defaults write /Library/Preferences/com.apple.alf globalstate -int 0
sudo launchctl unload /Library/LaunchDaemons/com.apple.alf.agent.plist

# Включить обратно:
sudo defaults write /Library/Preferences/com.apple.alf globalstate -int 1
sudo launchctl load /Library/LaunchDaemons/com.apple.alf.agent.plist
```

---

## Проверка Input System (Play Mode)

В Play Mode можно проверить Input System:

### Способ 1: InputSystemTest скрипт

1. Создайте пустой GameObject в сцене
2. Добавьте component **InputSystemTest**
3. Запустите Play Mode (Ctrl+P или Play button)
4. Консоль покажет:
   - ✓ Подключённые устройства ввода
   - ✓ Статус Keyboard и Mouse
   - ✓ Логи нажатых клавиш в реальном времени

### Способ 2: Input Debugger

1. Откройте **Window > Analysis > Input Debugger**
2. В левой панели выберите **Player > Keyboard**
3. Нажимайте клавиши WASD, E, G, L, P, S, V, стрелки
4. Должны появляться логи нажатий

### Проверка Нажатий

```
Expected Output при нажатии WASD:
- W pressed (Move Up)
- A pressed (Move Left)
- S pressed (Move Down)
- D pressed (Move Right)

Expected Output при нажатии Spell Keys:
- E pressed (Interact)
- G pressed (Throw)
- L pressed (Lumos)
- P pressed (Protego)
- S pressed (Stupefy)
- V pressed (Leviosa)

Expected Output при нажатии Arrow Keys (QTE):
- Up Arrow pressed (QTE Up)
- Down Arrow pressed (QTE Down)
- Left Arrow pressed (QTE Left)
- Right Arrow pressed (QTE Right)
```

---

## Troubleshooting

### "InputActions type not found"

**Решение:**
1. Убедитесь что InputActions.inputactions находится в правильной директории: `Assets/_Project/Input/`
2. Проверьте что Input System package установлен
3. В Unity Editor: нажмите Ctrl+R (или Cmd+R на Mac) для перекомпиляции

### "Input System Package conflicts with old Input Manager"

**Решение:**
- Это нормально при Active Input Handler = "Both"
- Используйте только новую Input System через InputManager или InputActions

### Firewall блокирует сетевые запросы

**Решение:**
1. Добавьте Unity.app в Firewall исключения (см. выше)
2. Убедитесь что при первом запуске .app вы нажали "Allow"
3. Проверьте System Settings > Network > Firewall Options

---

## Ссылки

- [Unity Input System Documentation](https://docs.unity3d.com/Packages/com.unity.inputsystem@latest)
- [Netcode for GameObjects](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@latest)
- [macOS Firewall Configuration](https://support.apple.com/en-us/102176)
