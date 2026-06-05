using UnityEngine;
using UnityEngine.SceneManagement;

public class Burak_SahneGecis2 : MonoBehaviour
{
    public string burak_HedefSahneAdi = "Burak_Sahne1";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Burak_Player_Tag"))
        {
            SceneManager.LoadScene(burak_HedefSahneAdi);
        }
    }
}