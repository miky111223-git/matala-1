using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class SetWinnerText : MonoBehaviour
{
    [SerializeField] private TMP_Text winnerText;
    
    private string winner;

    public void SetWinner(string winner)
    {
        this.winner = winner;
    }
    
    void OnEnable()
    {
        winnerText.text = $"{winner} wins!";
    }
}
