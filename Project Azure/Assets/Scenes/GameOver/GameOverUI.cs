using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameOverUI : MonoBehaviour
{

    private VisualElement root;
    private Button rebootButton;

    void Start()
    {

        root = GetComponent<UIDocument>().rootVisualElement;
        rebootButton = root.Query<Button>("RebootButton");

        rebootButton.clicked += reboot_button_clicked;
    }

    private void reboot_button_clicked()
    {

        SceneManager.LoadScene("HubMenu");
    }
}
