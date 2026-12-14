using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Services.Core;
using Unity.Services.Authentication;

public class MenuSceneLoader : MonoBehaviour
{
    private bool isLoading;

    public void OpenLobby()
    {
        Debug.Log("[Menu] OpenLobby called.");

        if (isLoading)
            return;

        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            Debug.LogError("[Menu] Unity Services not initialized.");
            return;
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            Debug.LogError("[Menu] Player is not signed in.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded("Lobby"))
        {
            Debug.LogError("[Menu] Lobby scene is not in Build Profiles.");
            return;
        }

        Debug.Log("[Menu] Loading Lobby scene...");

        isLoading = true;

        SceneManager.LoadSceneAsync("Lobby");
    }
}