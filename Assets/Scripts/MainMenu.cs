using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public void Quit()
    {
        Application.Quit(); // the entire point of this script is to just close the game
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}