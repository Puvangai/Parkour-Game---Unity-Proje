using UnityEngine;
using UnityEngine.SceneManagement;

public class Burak_TuzakKontrol : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Burak_Player_Tag"))
        {
            string burak_SuankiSahne = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(burak_SuankiSahne);
        }
    }
}