using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class MenuManager : MonoBehaviour
{
    private List<string> possibleNextScenes = new List<string> { "LearnScene1" };
    public List<string> allSceneNames; // List of all scene names in the game
    public Dictionary<string, List<string>> nextScenesByVisitedScene = new Dictionary<string, List<string>>()
    {
        {"LearnScene1", new List<string>{"TestScene1"}},
    };
    public int maxVisitsPerScene = 3; // Maximum number of times a scene can be visited

    private Dictionary<string, int> visitsByScene = new Dictionary<string, int>();

    private void Start()
    {
        DontDestroyOnLoad(this.gameObject); // Make sure the SceneLoader persists across scene changes
    }

    public void OnStartLearning()
    {
        // Build the list of possible next scenes based on the visited scenes
        List<string> visitedScenes = GetVisitedScenes();

        foreach (string visitedScene in visitedScenes)
        {
            if (nextScenesByVisitedScene.ContainsKey(visitedScene))
            {
                possibleNextScenes.AddRange(nextScenesByVisitedScene[visitedScene]);
            }
        }
        possibleNextScenes.AddRange(allSceneNames);
        possibleNextScenes.Remove(SceneManager.GetActiveScene().name);

        // Remove any scenes that have been visited maxVisitsPerScene times
        possibleNextScenes.RemoveAll(sceneName => visitsByScene.ContainsKey(sceneName) && visitsByScene[sceneName] >= maxVisitsPerScene);

        // Load a random scene from the possible next scenes
        if (possibleNextScenes.Count > 0)
        {
            int randomIndex = Random.Range(0, possibleNextScenes.Count);
            SceneManager.LoadScene(possibleNextScenes[randomIndex]);
            string nextSceneName = possibleNextScenes[randomIndex];
            if (!visitsByScene.ContainsKey(nextSceneName))
            {
                visitsByScene[nextSceneName] = 1;
            }
            else
            {
                visitsByScene[nextSceneName]++;
            }
        }

        // Save the list of visited scenes to PlayerPrefs
        SaveVisitedScenes(GetVisitedScenes());

        // Save the list of possible next scenes to PlayerPrefs
        string possibleNextScenesJson = JsonUtility.ToJson(possibleNextScenes);
        PlayerPrefs.SetString("PossibleNextScenes", possibleNextScenesJson);
    }

    private List<string> GetVisitedScenes()
    {
        // Get the list of visited scenes from PlayerPrefs
        List<string> visitedScenes = new List<string>();
        if (PlayerPrefs.HasKey("VisitedScenes"))
        {
            string visitedScenesJson = PlayerPrefs.GetString("VisitedScenes");
            visitedScenes = JsonUtility.FromJson<List<string>>(visitedScenesJson);
        }
        return visitedScenes;
    }

    private void SaveVisitedScenes(List<string> visitedScenes)
    {
        // Serialize the visitsByScene dictionary to a JSON string
        string visitsBySceneJson = JsonUtility.ToJson(visitsByScene);

        // Store the JSON string in PlayerPrefs
        PlayerPrefs.SetString("VisitedScenes", visitsBySceneJson);

        // Store the last visited scene in PlayerPrefs
        string lastVisitedScene = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString("LastVisitedScene", lastVisitedScene);
    }
}
