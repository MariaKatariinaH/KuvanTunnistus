using UnityEngine;

public class ScreenShot : MonoBehaviour
{
    private ImageClass imageClass;

    void Start()
    {
        imageClass = GetComponent<ImageClass>();
        if (imageClass == null)
        {
            Debug.LogError("ImageClass puuttuu MainCamerasta!");
        }
    }
    public Texture2D TakePhoto()
    {
        RenderTexture rt = new RenderTexture(640, 480, 24);
        Camera.main.targetTexture = rt;
        Texture2D screenShot = new Texture2D(640, 480, TextureFormat.RGB24, false);
        Camera.main.Render();
        RenderTexture.active = rt;
        screenShot.ReadPixels(new Rect(0, 0, 640, 480), 0, 0);
        Camera.main.targetTexture = null;
        RenderTexture.active = null;

        Destroy(rt);


        return screenShot;
    }
    private static void SaveTextureToPNG(Texture2D texture, string path)
    {
        byte[] bytes = texture.EncodeToPNG();
        System.IO.File.WriteAllBytes(path, bytes);
        Debug.Log(path);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            Debug.Log("Kuva otettu");
            //Take screenshot
            Texture2D texture = TakePhoto();

            //Save screenshot
            SaveTextureToPNG(texture, Application.dataPath + "/1.png");
            imageClass.ClassifyImage(texture);
        }
    }
}
