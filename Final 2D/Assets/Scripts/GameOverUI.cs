using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to the Text Components for the
    //      various points texts.
    [SerializeField] private TextMeshProUGUI _commonPointsText;
    [SerializeField] private TextMeshProUGUI _uncommonPointsText;
    [SerializeField] private TextMeshProUGUI _rarePointsText;
    [SerializeField] private TextMeshProUGUI _finalPointsText;


    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);
        // Update the points text with the final scores.
        _commonPointsText.text =
            "Common: " + commonPoints;

        _uncommonPointsText.text =
            "Uncommon: " + uncommonPoints;

        _rarePointsText.text =
            "Rare: " + rarePoints;

        _finalPointsText.text =
            "Final score: " + finalPoints;
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
