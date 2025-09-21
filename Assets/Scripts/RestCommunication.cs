using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class RestCommunication : MonoBehaviour
{    
    public static string Texture2DToBase64(Texture2D texture2D)
    {
        byte[] bytes = texture2D.EncodeToPNG();
        return Convert.ToBase64String(bytes);
    }

    public IEnumerator Send(string base64)
    {

        // Send json to backend
        using (UnityWebRequest www = UnityWebRequest.Post("https://8da42c0cb0a9.ngrok-free.app",
        "{\"img\": \"" + base64 + "\"}", "application/json"))
        {
            yield return www.SendWebRequest();

            if (www.result!= UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                Debug.Log(www.downloadHandler.text);
            }
        }
    }
    

}
