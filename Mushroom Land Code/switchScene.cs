using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;


public class switchScene : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI menuText;
    
    public void onClick(InputAction.CallbackContext ctx)
    {
        SceneManager.LoadScene("Project4_Scene", LoadSceneMode.Single);
    }
}
