using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public AppState currentState = AppState.Idle;
    [SerializeField] public string startCamera = "Camera";
    public enum AppState
    {
        Idle,
        LoadingModel,
        Running,
        Error
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetState(AppState newState)
    {
        currentState = newState;
        Debug.Log("Game state changed to: " + newState.ToString());
    }

    public async void InitScene(string messageDtoJson)
    {
        InitMessageDto messageDto = JsonConvert.DeserializeObject<InitMessageDto>(messageDtoJson);
        SetState(AppState.LoadingModel);
        LoadModel(messageDto.mainModelLocation);
        if (messageDto.modelLocations != null)
        {
            foreach (string uri in messageDto.modelLocations)
            {
                LoadModel(uri);
            }
        }
        CameraManager.instance.SetActiveCamera(startCamera);
        SetState(AppState.Running);
    }

    private async void LoadModel(string uri)
    {
        bool success = await ModelLoadingManager.instance.LoadModelFromUri(uri);
        if (success)
        {
            ModelLoadingManager.instance.InitModelObjects();
        }
        ObjectManager.instance.UpdateManagedObjects();
    }
}
