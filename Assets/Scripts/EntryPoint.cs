using UnityEngine;

namespace Assets.Scripts
{
    public class EntryPoint : MonoBehaviour
    {
        [SerializeField] private Game game;
        [SerializeField] private Spawner spawner;
        [SerializeField] private Timer timer;
        [SerializeField] private ClickHandler clickHandler;
        [SerializeField] private CharacterBehavior characterBehavior;
        [SerializeField] private UIHandler uiHandler;
        [SerializeField] private Counter counter;
        [SerializeField] private Ads ads;

        private void Start()
        {
            InitGame();
            SetSpawner();
            SetTimer();
            SetUiHandler();
        }
        private void InitGame()
        {
            game.SetCharacterBehavior(characterBehavior);
            game.SetClickHandler(clickHandler);
            game.SetUiHandler(uiHandler);
        }
        private void SetSpawner()
        {
            spawner.SetGame(game);
        }
        private void SetTimer()
        {
            timer.SetCharacterBeh(characterBehavior);
            timer.SetClickHandler(clickHandler);
            timer.SetUiHandler(uiHandler);
        }
        private void SetUiHandler()
        {
            uiHandler.SetAds(ads);
            uiHandler.SetCounter(counter);
        }
    }
}