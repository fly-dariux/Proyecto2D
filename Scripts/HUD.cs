using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HUD : MonoBehaviour
{
  [SerializeField] private TextMeshProUGUI timerText;
  [SerializeField] private TextMeshProUGUI killCountText;
  private int killcount;
  public static HUD Instance;
  [SerializeField] private GameObject GameOverHUD;

  private void Awake()
  {
    Instance = this;
    Time.timeScale =1;

  }

  private void Update()
  {
    timerText.text=Time.time.ToString("F2")+"s";
  }

  public void GameOver()
  {
    Time.timeScale = 0.5f;
    GameOverHUD.SetActive(true);
  }
  public void RestartLevel()
  {
    int sceneIndex = SceneManager.GetActiveScene().buildIndex;
    SceneManager.LoadScene(sceneIndex);
  }

  public void AddKillCount()
  {
    killcount++;
    killCountText.text = killcount.ToString();
  }
}
