using UnityEngine;

public class CameraManager : MonoBehaviour
{
    // The default position of the camera, for all screens except explore mode.
    public Vector3 defaultPosition = new Vector3(8f, 2.5f, -10f);

    // Singleton
    public static CameraManager I;

    // + Initialization
    void Awake()
    {
        if (I == null || I == this)
            I = this;
        else
            Destroy(gameObject);

        // Remember default position.
        // defaultPosition = Camera.main.transform.position;
    }

    // Reset the main camera to its default position.
    public void ResetToDefaultPosition()
    {
        Camera.main.transform.position = defaultPosition;
    }

    // + Explore
    void FixedUpdate()
    {
        // While in explore mode, follow the player.
        if (GM.I.gameObject.activeSelf)
            FollowPlayer();
        else
            ResetToDefaultPosition(); // TBD: Optimize!
    }

    // Set the camera's position to the player's position, except keeping z.
    public void FollowPlayer()
    {
        // Flight
        if (FlightManager.I.gameObject.activeSelf)
        {
            // While flying through space, follow the player's x but lock the camera's y.
            // Also stay within boundaries.
            if (GM.I.player.transform.position.x > 0 &&
            GM.I.player.transform.position.x < FlightManager.I.GetFlightMap().goal.transform.position.x)
            {
                Camera.main.transform.position = new Vector3(GM.I.player.transform.position.x,
                                                             0,
                                                             defaultPosition.z);
            }
        }
        // Explore
        else
        {
            // While exploring a planet, fully follow the player in both x and y.
            Camera.main.transform.position = new Vector3(GM.I.player.transform.position.x,
                                                         GM.I.player.transform.position.y,
                                                         defaultPosition.z);
        }
    }
}
