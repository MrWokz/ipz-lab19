# Лабораторна робота №19. Патерн Facade

**Мета:** надати простий єдиний інтерфейс до складної системи.

Сцена: `Assets/Lab19_Facade/Scenes/Lab19_Facade.unity` (об'єкт `GameController`).

## Що реалізовано
- `Subsystems.cs` — підсистеми `AudioSystem`, `SaveSystem`, `UISystem`, `AnalyticsSystem` (додана до фасаду без змін клієнта) та підсистеми бою.
- `Facades.cs` — `GameFacade` (`StartGame()`, `ExitGame()`), `GameController` (клієнт; `Escape` викликає `ExitGame()`).
- **Самостійна робота:** `BattleFacade` (`StartBattle()`, `Attack()`, `EndBattle()`) об'єднує анімацію, звук, обчислення шкоди й UI; порядок викликів видно в Console.

## Чим відрізняється від Adapter
Facade спрощує та об'єднує кілька підсистем, не змінюючи їхніх інтерфейсів; Adapter перетворює один інтерфейс на інший.

## Як відкрити
Відкрити теку проєкту в Unity Hub (**Unity 6.3 LTS, 6000.3.29f1**), відкрити сцену з теки `Assets/Lab19_Facade/Scenes` і натиснути **Play**.
