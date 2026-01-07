using UnityEngine;
using UnityEngine.SceneManagement; // Sahne değişimi için şart!

public class MainMenuManager : MonoBehaviour
{
    public void OyunuBaslat()
    {
        // "SampleScene"  oyununun olduğu asıl sahne adı.
        
        SceneManager.LoadScene("SampleScene");
    }

    public void OyundanCik()
    {
        Debug.Log("Oyundan Çıkıldı!"); // Bu yazı editörde çalıştığımı gösterir
        Application.Quit();
    }
}