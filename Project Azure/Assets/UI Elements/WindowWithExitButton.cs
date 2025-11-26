using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

// MADE FOR NON-HIERARCHAL WINDOWS, WILL ONLY GET ONE EXIT BUTTON
public class WindowWithExitButton : MonoBehaviour
{

    public string sceneName;

    void Start()
    {
        
        VisualElement root = this.GetComponent<UIDocument>().rootVisualElement;

        Button exitButton = root.Query<Button>("ExitButton");
        Button test = root.Query<Button>("DoesNotExist");
    
        exitButton.clicked += () => { SceneManager.LoadScene(sceneName); };
    }
}