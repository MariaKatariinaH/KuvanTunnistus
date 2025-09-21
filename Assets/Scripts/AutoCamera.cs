using UnityEngine;

public class AutoCamera : MonoBehaviour
{
    [SerializeField] private float interval = 0; // ei kuvaa
    private float timer = 0f;

    private ImageClass imageClass;
    private ScreenShot screenShot;

    void Start()
    {
        // haetaan muilta komponenteilta
        imageClass = GetComponent<ImageClass>();
        screenShot = GetComponent<ScreenShot>();

        if (imageClass == null)
        {
            Debug.LogError("ImageClass-komponenttia ei löytynyt samasta GameObjectista!");
        }

        if (screenShot == null)
        {
            Debug.LogError("ScreenShot-komponenttia ei löytynyt samasta GameObjectista!");
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer = 0f;
            TakeAndSend();
        }

        // Manuaalinen testaus
        if (Input.GetKeyDown(KeyCode.N))
        {
            TakeAndSend();
        }
    }

    private void TakeAndSend()
    {
        if (screenShot == null || imageClass == null)
        {
            Debug.LogError("Komponentteja puuttuu, ei voida ottaa kuvaa.");
            return;
        }

        Texture2D texture = screenShot.TakePhoto(); // otetaan kuva kamerasta
        imageClass.ClassifyImage(texture);          // lähetetään Flaskille
    }
}
