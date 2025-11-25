using UnityEngine;
using UnityEngine.SceneManagement;

public class OOPExit : Identity
{
    private bool playerWon = false;

    // We don’t need OnTriggerEnter2D anymore, but you can keep it just in case
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (playerWon) return;

        OOPPlayer player = col.GetComponent<OOPPlayer>();
        if (player != null)
        {
            playerWon = true;
            WinGame();
        }
    }

    // ✅ Make it public so OOPPlayer can call it directly
    public void WinGame()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.ShowEndScreen();
    }

}
