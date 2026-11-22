using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GLTFast;
using GLTFast.Schema;
using Newtonsoft.Json;
using UnityEngine;

public class ModelLoadingManager : MonoBehaviour
{
    public static ModelLoadingManager instance;
    public event Action OnModelLoaded;
    [SerializeField]
    private Transform modelParent;
    [SerializeField]
    private Dictionary<Transform, bool> modelsToInitializationStatus = new();
    [SerializeField]
    private bool loadDebugModelFromDisk = false;
    [SerializeField]
    private string debugModelUri = "";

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

    void Start()
    {
#if UNITY_EDITOR
        if (loadDebugModelFromDisk)
        {
            InitMessageDto dto = new InitMessageDto(debugModelUri, null);
            string initMessage = JsonConvert.SerializeObject(dto);
            GameManager.instance.InitScene(initMessage);
        }
#endif
    }


    public async Task<bool> LoadModelFromUri(string uri)
    {
        var gltf = new GltfImport();
        var settings = new ImportSettings {
            GenerateMipMaps = true,
            AnisotropicFilterLevel = 3,
            NodeNameMethod = NameImportMethod.OriginalUnique
        };
        // Load the glTF and pass along the settings
        bool success = await gltf.Load(uri, settings);

        if (success) {
            var container = InstantiateNewModelParent(uri);
            await gltf.InstantiateMainSceneAsync(container);
            OnModelLoaded?.Invoke();
            return true;
        }
        else {
            Debug.LogError("Loading glTF failed!");
            return false;
        }
    }

    private Transform InstantiateNewModelParent(string uriString)
    {
        string[] uriParts = uriString.Split("/");
        string filename = uriParts[uriParts.Length - 1].Trim();
        if (filename == "") {
            // No 2 nodes should share a name, because we want them to be accessible via name
            int currentNodes = modelsToInitializationStatus.Count;
            filename = "Node" + currentNodes.ToString();
        }
        var container = new GameObject(filename).transform;
        container.SetParent(modelParent);
        modelsToInitializationStatus.Add(container, false);
        return container;

    }

    public void InitModelObjects()
    {
        List<Transform> uninitialized = modelsToInitializationStatus
            .Where(e => !e.Value)
            .Select(e => e.Key)
            .ToList();

        foreach (Transform model in uninitialized)
        {
            foreach (Transform child in model)
            {
                AddStateUpdaterRecursively(child);
            }

            modelsToInitializationStatus[model] = true;
        }
    }

    private void AddStateUpdaterRecursively(Transform parent)
    {
        TryActivateCamera(parent);
        parent.gameObject.AddComponent<StateUpdater>();
        parent.gameObject.AddComponent<OnClickListener>();
        parent.gameObject.AddComponent<MeshCollider>();
        foreach (Transform child in parent)
        {
            AddStateUpdaterRecursively(child);
        }
    }
    private bool TryActivateCamera(Transform transform)
    {
        // Initially importet cameras are disables, so we have to enable them
        UnityEngine.Camera camera = transform.gameObject.GetComponent<UnityEngine.Camera>();
        if (camera == null) return false;
        camera.enabled = true;
        return true;
    }
}
