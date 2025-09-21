using System.Collections;
using UnityEngine;

public class ImageClass : MonoBehaviour
{
    private RestCommunication rest;

    void Start()
    {
        rest = GetComponent<RestCommunication>();
        if (rest == null)
        {
            rest = gameObject.AddComponent<RestCommunication>();
        }
    }

    public void ClassifyImage(Texture2D texture)
    {
        // Debug: tallennetaan kuva persistentDataPathiin
        string path = Application.persistentDataPath + "/debug_unity.png";
        System.IO.File.WriteAllBytes(path, texture.EncodeToPNG());
        Debug.Log("Tallennettu kuva: " + path);

        string base64 = RestCommunication.Texture2DToBase64(texture);
        StartCoroutine(rest.Send(base64));
    }
}
