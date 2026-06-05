using UnityEngine;
using UnityEngine.SceneManagement;

public class Burak_SahneGecis : MonoBehaviour
{
    public string burak_HedefSahneAdi = "Burak_Sahne2";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Burak_Player_Tag"))
        {
            SceneManager.LoadScene(burak_HedefSahneAdi);
        }
    }
}