using UnityEngine;

// Parallax moves an object in relation to the camera to simulate depth visually.
public class Parallax : MonoBehaviour
{
    [Tooltip("Fraction of camera movement the layer shows on screen. 0 = glued to the screen (infinitely far), 1 = glued to the world.")]
    [Range(0f, 1f)] public float speed = 0.1f;

    Transform cam;
    Vector2 camStart;
    Vector2 startOffset;
    Vector2 tile;

    void Start()
    {
        Camera c = Camera.main;
        cam = c.transform;
        camStart = cam.position;
        startOffset = (Vector2)transform.position - camStart;

        var sr = GetComponent<SpriteRenderer>();
        Vector2 spriteSize = sr.sprite.bounds.size;
        tile = Vector2.Scale(spriteSize, transform.lossyScale);

        // Tile enough copies to cover the screen plus one extra, so wrapping never shows an edge
        float screenH = c.orthographicSize * 2f;
        Vector2 screen = new Vector2(screenH * c.aspect, screenH);
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(
            (Mathf.Ceil(screen.x / tile.x) + 1f) * spriteSize.x,
            (Mathf.Ceil(screen.y / tile.y) + 1f) * spriteSize.y);
    }

    void LateUpdate()
    {
        Vector2 camPos = cam.position;
        Vector2 offset = startOffset - (camPos - camStart) * speed;

        // Shifting by a whole tile looks identical, so keep the offset within half a tile of the camera
        offset.x = Mathf.Repeat(offset.x + tile.x * 0.5f, tile.x) - tile.x * 0.5f;
        offset.y = Mathf.Repeat(offset.y + tile.y * 0.5f, tile.y) - tile.y * 0.5f;

        transform.position = new Vector3(camPos.x + offset.x, camPos.y + offset.y, transform.position.z);
    }
}