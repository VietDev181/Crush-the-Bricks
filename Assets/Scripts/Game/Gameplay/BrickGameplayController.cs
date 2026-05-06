using UnityEngine;
using UnityEngine.EventSystems;

public class BrickGameplayController : MonoBehaviour
{
    [Header("Gameplay refs")]
    [SerializeField] private TimingBarView timingBar;
    [SerializeField] private BrickView brick;
    [SerializeField] private PlayerView player;

    [Header("Input")]
    [SerializeField] private KeyCode tapKey = KeyCode.Space;
    [SerializeField] private bool acceptMouseClick = true;
    [SerializeField] private bool acceptTouch = true;

    private IGameService gameService;
    private IAudioService audioService;
    private int currentScore;
    private bool inputLocked = true;
    private bool initialized;

    public void Initialize(IGameService game, IAudioService audio)
    {
        gameService = game;
        audioService = audio;

        gameService.OnScoreChanged += HandleScoreChanged;
        initialized = true;

        StartCycle();
    }

    private void OnDestroy()
    {
        if (gameService != null)
            gameService.OnScoreChanged -= HandleScoreChanged;
    }

    private void HandleScoreChanged(int score)
    {
        currentScore = score;
    }

    private void StartCycle()
    {
        inputLocked = true;
        if (timingBar != null) timingBar.Deactivate();
        if (brick != null)
        {
            brick.Spawn(OnBrickEntered);
        }
        else
        {
            OnBrickEntered();
        }
    }

    private void OnBrickEntered()
    {
        if (timingBar != null) timingBar.Activate(currentScore);
        inputLocked = false;
    }

    private void Update()
    {
        if (!initialized) return;
        if (gameService.StateMachine.CurrentStateType != GameStateType.Playing) return;
        if (inputLocked) return;
        if (Time.timeScale == 0f) return;

        if (IsTapPressed())
        {
            HandleTap();
        }
    }

    private bool IsTapPressed()
    {
        if (Input.GetKeyDown(tapKey)) return true;

        if (acceptTouch && Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase != TouchPhase.Began) return false;
            return !IsPointerOverUI(t.fingerId);
        }

        if (acceptMouseClick && Input.GetMouseButtonDown(0))
            return !IsPointerOverUI(-1);

        return false;
    }

    private bool IsPointerOverUI(int pointerId)
    {
        if (EventSystem.current == null) return false;
        return pointerId < 0
            ? EventSystem.current.IsPointerOverGameObject()
            : EventSystem.current.IsPointerOverGameObject(pointerId);
    }

    private void HandleTap()
    {
        inputLocked = true;

        if (player != null) player.PlayAttack();

        bool hit = timingBar != null && timingBar.IsInTargetZone();
        if (timingBar != null) timingBar.Deactivate();

        if (hit)
        {
            audioService?.PlayClickSFX();
            gameService.AddScore(1);
            if (brick != null)
                brick.Break(StartCycle);
            else
                StartCycle();
        }
        else
        {
            gameService.GameOver();
        }
    }
}
