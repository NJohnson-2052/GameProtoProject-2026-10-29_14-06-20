using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private bool gameWon = false;
    private GUIStyle titleStyle;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;   // make sure a restart never starts frozen
    }

    public void Win()
    {
        if (gameWon) return;
        gameWon = true;
        Time.timeScale = 0f;   // freezes movement, bullets, and physics
    }

    void OnGUI()
    {
        if (!gameWon) return;

        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label);
            titleStyle.fontSize = 48;
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.alignment = TextAnchor.MiddleCenter;
            titleStyle.normal.textColor = Color.white;
        }

        // Dim the screen
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        // Title
        GUI.Label(new Rect(0, Screen.height / 2f - 100f, Screen.width, 80f), "BOSS DEFEATED!", titleStyle);

        // Restart button
        if (GUI.Button(new Rect(Screen.width / 2f - 100f, Screen.height / 2f, 200f, 50f), "Restart"))
        {
            Restart();
        }
    }

    void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}