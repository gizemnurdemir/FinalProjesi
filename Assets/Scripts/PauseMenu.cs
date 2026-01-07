using UnityEngine;
using UnityEngine.SceneManagement; // Sahne değişimi için şart!

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI; // O siyah perdeyi (PauseMenu) buraya atadım
    public static bool GameIsPaused = false; // Oyunun durup durmadığını takip eder

    void Update()
    {
        // ESC tuşuna basılınca çalışır
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameIsPaused)
            {
                DevamEt(); // Zaten durmuşsa devam ettir
            }
            else
            {
                Durdur(); // Durmamışsa durdur
            }
        }
    }

    public void DevamEt()
    {
        pauseMenuUI.SetActive(false); // Menüyü gizle
        Time.timeScale = 1f;          // Zamanı normal hıza al (1)
        GameIsPaused = false;
    }

    public void Durdur()
    {
        pauseMenuUI.SetActive(true);  // Menüyü göster
        Time.timeScale = 0f;          // Zamanı dondur (0)
        GameIsPaused = true;
    }

    public void AnaMenuyeDon()
    {
        Time.timeScale = 1f;            // Menüye dönerken zamanı düzeltmeliyim!
        SceneManager.LoadScene("Menu"); // "Menu"  ana menü sahnenin adı olmalı
    }
}
