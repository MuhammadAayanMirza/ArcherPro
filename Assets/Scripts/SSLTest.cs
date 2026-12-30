using UnityEngine;
using System;
using System.Net.Http;
using System.Threading.Tasks;

public class SSLTest : MonoBehaviour
{
    async void Start()
    {
        Debug.Log("NATIVE SSL TEST STARTED");

        try
        {
            using (HttpClient client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(20);

                HttpResponseMessage response =
                    await client.GetAsync(
                        "https://hackatime.hackclub.com/"
                    );

                Debug.Log("STATUS: " + response.StatusCode);
                Debug.Log("SUCCESS: " + response.IsSuccessStatusCode);
            }
        }
        catch (Exception e)
        {
            Debug.LogError("NATIVE HTTPS ERROR: " + e);
        }
    }
}