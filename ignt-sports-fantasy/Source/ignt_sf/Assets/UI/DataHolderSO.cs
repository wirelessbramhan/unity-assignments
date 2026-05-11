using UnityEngine;
using System.Text;
using System;
using com.krafton.fantasysports.core;
using UnityEngine.Networking;
using System.Collections;

namespace com.krafton.fantasysports.UI
{
    //user_id *(string)
    //login_type *(int)
    //device_id *(string)
    //device_type *(string)
    //google_id (string)
    //team_name (string)
    //country_code (string)
    [Serializable]
    public class AuthData
    {
        public string user_id;
        public int login_type;
        public string device_id;
        public string device_type;
        public string google_id;
        public string team_name;
        public string country_code;

        public AuthData(bool isDummy)
        {
            if (isDummy)
            {
                user_id = "user_sarbajit_" + DateTime.UtcNow.DayOfWeek;
                login_type = 2;
                device_type = "android";
                device_id = "CPH2619";
                team_name = "Jeet's Team X";
                country_code = "ind";
                google_id = "adcdefghijkl";
            }
        }
    }

    [CreateAssetMenu]
    public class DataHolderSO : MonoBehaviour
    {
        [SerializeField, TextArea] private string authResponse;
        [SerializeField] private AuthData authData;
        // private Thread clientReceiveThread;
        // public string serverIP = "127.0.0.1"; // Replace with your server IP
        // public int port = 5000; // Replace with your server port

        private const string ApiUrl = "http://ignt-sf-dev-alb-1581077846.ap-south-1.elb.amazonaws.com"; // Backend API goes here

        [ContextMenu("Get Call")]
        private void CheckResponse()
        {
            StartCoroutine(GetJsonData());
        }

        IEnumerator GetJsonData()
        {
            // Create a UnityWebRequest for a GET request
            using UnityWebRequest webRequest = UnityWebRequest.Get(ApiUrl);
            // Send the request and wait for a response
            yield return webRequest.SendWebRequest();

            // Check for network or HTTP errors
            if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + webRequest.error);
            }
            else
            {
                // Request was successful, get the downloaded text
                string jsonText = webRequest.downloadHandler.text;
                Debug.Log("Received: " + jsonText);

                //Show string in inspector
                authResponse = jsonText;

                // Parse the JSON data into a C# object using JsonUtility
            }
        }

        [ContextMenu("Post Call")]
        public void PostAuthData()
        {
            authData = new AuthData(true);
            StartCoroutine(PostRequest(ApiUrl, authData));
        }

        public IEnumerator PostRequest(string url, AuthData userToSend)
        {
            // Convert the C# object to a JSON string
            string jsonBody = JsonUtility.ToJson(userToSend);

            // Create the UnityWebRequest object using 'using' to ensure automatic disposal (prevents memory leaks)
            using UnityWebRequest request = new UnityWebRequest(url, "POST");
            byte[] rawBody = Encoding.UTF8.GetBytes(jsonBody);
            request.uploadHandler = (UploadHandler)new UploadHandlerRaw(rawBody);
            request.downloadHandler = (DownloadHandler)new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            // Send the request and wait for a response
            yield return request.SendWebRequest();

            // Check for errors
            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + request.error);
            }
            else
            {
                // Request successful, process the received JSON
                Debug.Log("Received: " + request.downloadHandler.text);

                // Deserialize the JSON response into a C# object
                string jsonResponse = request.downloadHandler.text;
                authResponse = jsonResponse;

                // Use the received data
                ResponseData responseData = JsonUtility.FromJson<ResponseData>(jsonResponse);
            }
        }

        public IEnumerator GetLeagues()
        {
            using var www = UnityWebRequest.Get(ApiUrl);

            www.SetRequestHeader("Content-Type", "application/json");

            yield return www.SendWebRequest();

            // Check for errors
            if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + www.error);
            }

            else
            {
                // Request successful, process the received JSON
                Debug.Log("Received: " + www.downloadHandler.text);

                // Deserialize the JSON response into a C# object
                string jsonResponse = www.downloadHandler.text;
                authResponse = jsonResponse;

                // Use the received data
                ResponseData responseData = JsonUtility.FromJson<ResponseData>(jsonResponse);
            }
        }

        // public IEnumerator GetLeagueList(string url)
        // {
        //     try
        //     {
        //         using var www = UnityWebRequest.Get(url);

        //         www.SetRequestHeader("Content-Type", "application/json");

        //         var operation = www.SendWebRequest();

        //         while (!operation.isDone)
        //             await Task.Yield();

        //         if (www.result != UnityWebRequest.Result.Success)
        //             Debug.LogError($"Failed: {www.error}");

        //         var result = _serializationOption.Deserialize<TResultType>(www.downloadHandler.text);

        //         return result;
        //     }
        //     catch (Exception ex)
        //     {
        //         Debug.LogError($"{nameof(Get)} failed: {ex.Message}");
        //         return default;
        //     }
        // }
        public IEnumerator Post<TResultType>(string url, string form)
        {
            using var www = UnityWebRequest.PostWwwForm(url,form);

            www.SetRequestHeader("Content-Type", "application/json");

            var operation = www.SendWebRequest();
            yield return new WaitUntil(() => operation.isDone);

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Failed: {www.error}");
            }

            authResponse = www.downloadHandler.text;
        }
    }
}
