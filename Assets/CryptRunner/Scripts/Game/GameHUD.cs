using UnityEngine;
using RogueMini.Core;

// ============================================================================
// GameHUD
// Draws the text on top of the game: health, coins, potions, enemies left, the
// controls, the latest message and the win / lose text.
// It uses OnGUI (Unity's simple code-only GUI), so no Canvas or font has to be set up.
// The text appears in the Game view while playing.
// ============================================================================
public class GameHUD : MonoBehaviour
{
    // font 
    // :D
    [Min(8)] public int fontSize = 22;

    // OnGUI is called by Unity to draw the GUI
    void OnGUI()
    {
        GameManager game = GameManager.instance;
        if (game == null || game.player == null || game.player.health == null)
            return;

        PlayerStats player = game.player;

        // the text style: white, with the decided font size above
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = fontSize;
        style.normal.textColor = Color.white;

        float lineHeight = fontSize * 1.5f;

        // line 1: status
        string status = "HP " + player.health.Current + "/" + player.health.Max
                      + "     Coins " + player.inventory.Coins
                      + "     Potions " + player.inventory.Potions + "/" + Inventory.MaxPotions
                      + "     Enemies left " + game.EnemiesLeft();
        GUI.Label(new Rect(10, 10, 1500, lineHeight), status, style);

        // line 2: basic control schema
        GUI.Label(new Rect(10, 10 + lineHeight, 1500, lineHeight),
                  "WASD / Arrows: move     SPACE: sword     E: potion     R: restart", style);

        // line 3: the latest combat log/alert message (hitting enemy, criticals, receiving hits... blabla)
        if (game.HasMessage())
            GUI.Label(new Rect(10, 10 + 2 * lineHeight, 1500, lineHeight), game.GetMessage(), style);

        // BIG text in the middle of the screen when the run is over
        if (game.gameOver)
        {
            GUIStyle bigStyle = new GUIStyle(style);
            bigStyle.fontSize = fontSize * 2;
            bigStyle.alignment = TextAnchor.MiddleCenter;

            string endText;
            if (game.playerWon)
                endText = "YOU WIN!\nPress R to play again";
            else
                endText = "YOU DIED\nPress R to try again";

            GUI.Label(new Rect(0, 0, Screen.width, Screen.height), endText, bigStyle);
        }
    }
}
