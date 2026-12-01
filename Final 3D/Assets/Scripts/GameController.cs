using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private GameObject _katamari;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] private GameObject _startGameUI;
    [SerializeField] private GameObject _gameOverUI;

    // Add member variables to store references to all of the UI text.

    // The Runtime UI
    [SerializeField] private TMP_Text _gameTimer;
    [SerializeField] private TMP_Text _commonText;
    [SerializeField] private TMP_Text _uncommonText;
    [SerializeField] private TMP_Text _rareText;

    // The GameOver UI
    [SerializeField] private TMP_Text _finalCommonText;
    [SerializeField] private TMP_Text _finalUncommonText;
    [SerializeField] private TMP_Text _finalRareText;
    [SerializeField] private TMP_Text _totalText;

    private const int COMMON_MULT = 1;
    private const int UNCOMMON_MULT = 2;
    private const int RARE_MULT = 3;

    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;

    private float _timeRemaining;
    private bool _runGame;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        SetGameEnabled(false);
        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        if (_runGame)
        {
            _timeRemaining -= Time.deltaTime;
            
            // Update the game timer text.

            _gameTimer.text = Mathf.CeilToInt(_timeRemaining).ToString();

            if (_timeRemaining <= 0)
            {
                _gameTimer.text = "0";
                EndGame();
            }
        }
    }

    // ------------------------------------------------------------------------
    public void StartGame()
    {
        _startGameUI.SetActive(false);
        _gameOverUI.SetActive(false);
        
        SetGameEnabled(true);

        _timeRemaining = _maxTimeSeconds;

        // Update the game timer text.
        _gameTimer.text = Mathf.CeilToInt(_timeRemaining).ToString();
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    // ------------------------------------------------------------------------
    private void EndGame()
    {
        SetGameEnabled(false);

        // Update the final score text in the game over UI.
        UpdateFinalScore();
        _gameOverUI.SetActive(true);
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void SetGameEnabled(bool enabled)
    {
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        _player.enabled = enabled;
        _katamari.SetActive(enabled);
        _runGame = enabled;

        _commonText.gameObject.SetActive(enabled);
        _commonText.transform.parent.gameObject.SetActive(enabled);

        _uncommonText.gameObject.SetActive(enabled);
        _uncommonText.transform.parent.gameObject.SetActive(enabled);

        _rareText.gameObject.SetActive(enabled);
        _rareText.transform.parent.gameObject.SetActive(enabled);

        _gameTimer.gameObject.SetActive(enabled);
        _gameTimer.transform.parent.gameObject.SetActive(enabled);
    }

    // ------------------------------------------------------------------------
    // Add a paramter to this method to represent the item's rarity.
    public void CollectItem (itemRarity rarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch (rarity)
        {
            case itemRarity.Common:
                _commonPoints++;
                break;
            case itemRarity.Uncommon:
                _uncommonPoints++;
                break;
            case itemRarity.Rare:
                _rarePoints++;
                break;
            default:
                _commonPoints++;
                break;
        }

        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    public void RemoveItem (itemRarity rarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        
        switch (rarity)
        {
            case itemRarity.Common:
                _commonPoints--;
                break;
            case itemRarity.Uncommon:
                _uncommonPoints--;
                break;
            case itemRarity.Rare:
                _rarePoints--;
                break;
            default:
                _commonPoints--;
                break;
        }

        UpdatePointsText();
    }

    // ------------------------------------------------------------------------

    private void UpdateFinalScore()
    {
        int commonTotal = _commonPoints * COMMON_MULT;
        int uncommonTotal = _uncommonPoints * UNCOMMON_MULT;
        int rareTotal = _rarePoints * RARE_MULT;

        int finalTotal = commonTotal + uncommonTotal + rareTotal;

        _finalCommonText.text = "Common: " + _commonPoints.ToString("D2");
        _finalUncommonText.text = "Uncommon: " + _uncommonPoints.ToString("D2");
        _finalRareText.text = "Rare: " + _rarePoints.ToString("D2");

        _totalText.text = "Final Score: " + finalTotal.ToString("D2");
    }
    private void UpdatePointsText()
    {
        _commonText.text = "Common: " + _commonPoints.ToString("D2");
        _uncommonText.text = "Uncommon: " + _uncommonPoints.ToString("D2");
        _rareText.text = "Rare: " + _rarePoints.ToString("D2");
    }
}