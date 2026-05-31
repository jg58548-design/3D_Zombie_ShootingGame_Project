using UnityEngine;

public class KeepBGM : MonoBehaviour
{
    public static KeepBGM instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
