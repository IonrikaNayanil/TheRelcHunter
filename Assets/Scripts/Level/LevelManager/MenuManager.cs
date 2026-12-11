using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    ///[SerializeField] private int chestNum;
    //[SerializeField] private int gemNum;
    //[SerializeField] private int enemiesNum;


    //private UIController _uiController;
    //private GameObject player;
    //private int _chestsMaxNum;
    //private int _rubyMaxNum;
    //private int _enemiesMaxNum;
    private void Start()
    {
        //_uiController = GameObject.Find("UI").GetComponent<UIController>();
        //player = GameObject.Find("NewPlayer");
        //_chestsMaxNum = (GameObject.FindObjectsByType<Chest>(FindObjectsSortMode.None) == null) ? (0) : (GameObject.FindObjectsByType<Chest>(FindObjectsSortMode.None).Length);
        //_rubyMaxNum = (GameObject.FindObjectsByType<Gem>(FindObjectsSortMode.None) == null) ? (0) : (GameObject.FindObjectsByType<Gem>(FindObjectsSortMode.None).Length);
        //_enemiesMaxNum = (GameObject.FindObjectsByType<EnemyEntity>(FindObjectsSortMode.None) == null) ? (0) : (GameObject.FindObjectsByType<EnemyEntity>(FindObjectsSortMode.None).Length);
    }


    public void GoToNextLevel()
    {
        int maxBuildIndex = SceneManager.sceneCountInBuildSettings - 1;
        
        if ((SceneManager.GetActiveScene().buildIndex + 1) <= maxBuildIndex)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void AppExit()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
