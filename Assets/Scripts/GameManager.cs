using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public float worldSpeed;
    public float adjustedWorldSpeed;
    public int critterCounter;
    private ObjectPooler boss1Pool;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void Start()
    {
        critterCounter = 0;
        boss1Pool = GameObject.Find("Boss1Pool").GetComponent<ObjectPooler>();
    }

    void Update()
    {
        adjustedWorldSpeed = worldSpeed * Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Escape) || (Input.GetKeyDown(KeyCode.P)) || Input.GetButtonDown("Fire3"))
        {
            Pause();
        }

        if (critterCounter > 15)
        {
            critterCounter = 0;
            // Instantiate(boss1, new Vector2(13f, 0), Quaternion.Euler(0, 0, -90));
            GameObject boss1 = boss1Pool.GetPooledObject();
            boss1.transform.position = new Vector2(15f, 0);
            boss1.transform.rotation = Quaternion.Euler(0, 0, -90);
            boss1.SetActive(true);
        }
    }

    public void Pause()
    {
        if (UIController.Instance.pausePanel.activeSelf == false)
        {
            UIController.Instance.pausePanel.SetActive(true);
            EventSystem.current.SetSelectedGameObject(null);
            Time.timeScale = 0f;
            AudioManager.Instance.PlaySound(AudioManager.Instance.pause);

        }
        else
        {
            UIController.Instance.pausePanel.SetActive(false);
            Time.timeScale = 1f;
            PlayerController.Instance.ExitBoosting(false);
            AudioManager.Instance.PlaySound(AudioManager.Instance.unpause);

        }
    }

    public void SetWorldSpeed(float speed)
    {
        worldSpeed = speed;
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();

#endif
    }

    public void GoToMainMenuScene()
    {
        SceneManager.LoadScene("MainMenu");

    }

    public void GoToGameOverScene()
    {
        StartCoroutine(ShowGameOverScene());
    }

    IEnumerator ShowGameOverScene()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene("GameOver");
    }
    
}
