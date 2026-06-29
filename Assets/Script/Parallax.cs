using UnityEngine;
using UnityEngine.Tilemaps;

public class Parallax : MonoBehaviour
{
    private float lenght, startPos;
    public GameObject cam;
    public float parallaxEfect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position.x;
        Tilemap tilemap = GetComponent<Tilemap>();
        if (tilemap != null)

        {
            lenght = tilemap.localBounds.size.x;
        }
        else

        {

            SpriteRenderer sRenderer = GetComponent<SpriteRenderer>();

            if (sRenderer != null)

            {

                lenght = sRenderer.bounds.size.x;
            }
        }
    }

    // Update is called once per frame
    void FixedUpdate()

    {

        float temp = (cam.transform.position.x * (1 - parallaxEfect));

        float distance = (cam.transform.position.x * parallaxEfect);

        transform.position = new Vector3(startPos + distance, transform.position.y, transform.position.z);
    }

}
