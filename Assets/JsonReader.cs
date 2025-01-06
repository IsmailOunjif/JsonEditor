using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Threading.Tasks;
using System.Collections;
using UnityEngine.UI;
using System;

[System.Serializable]
public class DataItem
{
    public string icon;
    public string url;
}

public class JsonReader : MonoBehaviour
{
    public string jsonUrl = "https://example.com/data.json";
    public List<DataItem> dataList;
    public GameObject Container;
    public GameObject Item;

    // Start is called before the first frame update
    private async void Start()
    {
        await FetchAndParseJson();

        foreach(DataItem item in dataList)
        {
            GameObject obj = Instantiate(Item, Container.transform);
            LoadImageFromURL(item.icon, obj.transform.GetChild(0).GetComponent<Image>());
        }
    }

    private async Task FetchAndParseJson()
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(jsonUrl))
        {
            // Send the request and wait for a response
            var asyncOperation = webRequest.SendWebRequest();
            while (!asyncOperation.isDone)
            {
                await Task.Yield();
            }

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                string jsonText = webRequest.downloadHandler.text;

                // Parse the JSON text into a list of DataItem objects
                dataList = JsonUtilityWrapper.FromJson<DataItem>(jsonText);
                Debug.Log($"Data Loaded: {dataList.Count} items found.");

                foreach (var item in dataList)
                {
                    Debug.Log($"Icon: {item.icon}, URL: {item.url}");
                }
            }
            else
            {
                Debug.LogError($"Error fetching JSON: {webRequest.error}");
            }
        }
    }


    public void LoadImageFromURL(string url, Image targetImage)
    {
        StartCoroutine(DownloadAndSetImage(url, targetImage));
    }

    private IEnumerator DownloadAndSetImage(string url,Image targetImage)
    {
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Texture2D texture = ((DownloadHandlerTexture)request.downloadHandler).texture;

                // Create sprite from the texture
                Sprite sprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f),
                    100f
                );

                // Assign to Image component
                if (targetImage != null)
                {
                    targetImage.sprite = sprite;
                }
            }
            else
            {
                Debug.LogError($"Failed to download image: {request.error}\nURL: {url}");
            }
        }
    }
}

public static class JsonUtilityWrapper
{
    public static List<T> FromJson<T>(string json)
    {
        string wrappedJson = "{\"items\":" + json + "}";
        Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(wrappedJson);
        return wrapper.items;
    }

    [System.Serializable]
    private class Wrapper<T>
    {
        public List<T> items;
    }
}
