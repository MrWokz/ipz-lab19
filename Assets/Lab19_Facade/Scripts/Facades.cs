using UnityEngine;

namespace Lab19
{
    /// <summary>Facade: єдиний простий API для запуску та завершення гри.</summary>
    public class GameFacade
    {
        private readonly AudioSystem audio = new AudioSystem();
        private readonly SaveSystem save = new SaveSystem();
        private readonly UISystem ui = new UISystem();
        private readonly AnalyticsSystem analytics = new AnalyticsSystem();

        public void StartGame()
        {
            audio.PlayMusic();
            ui.ShowMainMenu();
            save.LoadGame();
            analytics.TrackEvent("game_started");
            Debug.Log("Game started through Facade");
        }

        public void ExitGame()
        {
            save.SaveGame();
            audio.StopMusic();
            analytics.TrackEvent("game_exited");
            Debug.Log("Game exited through Facade");
        }
    }

    /// <summary>Самостійна робота: фасад бою об'єднує анімацію, звук, обчислення шкоди та UI.</summary>
    public class BattleFacade
    {
        private readonly AnimationSystem animation = new AnimationSystem();
        private readonly BattleSound sound = new BattleSound();
        private readonly DamageCalculator calculator = new DamageCalculator();
        private readonly BattleUI ui = new BattleUI();

        public void StartBattle()
        {
            Debug.Log("--- StartBattle ---");
            ui.ShowBattleHud();
            sound.PlayBattleTheme();
            animation.PlayIdleAnimation();
        }

        public void Attack(int attackPower, int defense)
        {
            animation.PlayAttackAnimation();
            int damage = calculator.Calculate(attackPower, defense);
            sound.PlayHitSound();
            ui.ShowDamage(damage);
        }

        public void EndBattle()
        {
            Debug.Log("--- EndBattle ---");
            sound.StopBattleTheme();
            ui.HideBattleHud();
        }
    }

    /// <summary>Клієнт: знає лише про фасад.</summary>
    public class GameController : MonoBehaviour
    {
        private readonly GameFacade game = new GameFacade();
        private readonly BattleFacade battle = new BattleFacade();

        void Start() => game.StartGame();

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) game.ExitGame();
        }

        void OnGUI()
        {
            if (GUI.Button(new Rect(10, 10, 200, 28), "StartGame()")) game.StartGame();
            if (GUI.Button(new Rect(10, 44, 200, 28), "ExitGame() (Escape)")) game.ExitGame();
            if (GUI.Button(new Rect(10, 90, 200, 28), "StartBattle()")) battle.StartBattle();
            if (GUI.Button(new Rect(10, 124, 200, 28), "Attack(30, 10)")) battle.Attack(30, 10);
            if (GUI.Button(new Rect(10, 158, 200, 28), "EndBattle()")) battle.EndBattle();
        }
    }
}
