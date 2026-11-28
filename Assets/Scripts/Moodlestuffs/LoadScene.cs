using UnityEngine;
using UnityEngine.SceneManagement;
public class LoadScene : MonoBehaviour
{
    public string _sceneToLoad;
    public bool _loadAdditive = true;

    public void LoadNow()
    {
        Time.timeScale = 1f; //if the player restarts from game over
        SceneManager.LoadScene(_sceneToLoad);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (_loadAdditive)
                SceneManager.LoadScene(_sceneToLoad, LoadSceneMode.Additive);
            else
            SceneManager.LoadScene(_sceneToLoad);
            gameObject.SetActive(false);
        }
    }
    
}
