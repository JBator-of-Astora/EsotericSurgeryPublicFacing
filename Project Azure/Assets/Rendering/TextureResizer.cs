using UnityEngine;
using UnityEngine.UIElements;

public class TextureResizer : MonoBehaviour
{
    
   

   void Start() {

        GetComponent<UIDocument>().panelSettings.targetTexture = new RenderTexture(Screen.width, Screen.height, 24);
    }
}
