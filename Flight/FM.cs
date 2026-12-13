using UnityEngine;

public class FM : MonoBehaviour
{
    // Singleton.
    public static FM I;

    // + Initialization
    public void Initialize()
    {
        // Singleton.
        I = this;
    }
}
