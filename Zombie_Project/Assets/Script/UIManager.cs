using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{
    public static UIManager instance{
        get{
            if (m_instance == null){
                m_instance = FindFirstObjectByType<UIManager>();
            }
            return m_instance;
        }
    }

    private static UIManager m_instance;

    public Text ammoText;

    public void UpdateAmmoText(int magAmmo, int ammoRemain){
        ammoText.text = magAmmo + "/" + ammoRemain;
    }
}
