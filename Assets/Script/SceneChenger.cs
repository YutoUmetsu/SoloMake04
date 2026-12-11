using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChenger : MonoBehaviour
{
    [SerializeField] string ChengeScene = "";

    public void SceneChenge()
    {
        SceneManager.LoadScene(ChengeScene);
    }
}
