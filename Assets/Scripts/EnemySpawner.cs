using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject tumbleweedPrefab;
    public Camera cam;
    public float interval = 2f;
    public float edgeMargin = 2f; //ultrawide support :(
    public float groundY = 1f;

    void Start() { InvokeRepeating(nameof(Spawn), 1f, interval); }
    Vector3 EdgePoint(float vx, float vy)
    {
        Ray ray = cam.ViewportPointToRay(new Vector3(vx, vy, 0));
        Plane plane = new Plane(Vector3.forward, Vector3.zero);
        return plane.Raycast(ray, out float d) ? ray.GetPoint(d) : Vector3.zero;
    }

    void Spawn()
    {
        float left = EdgePoint(0f, 0.5f).x;
        float right = EdgePoint(1f, 0.5f).x;
        float top = EdgePoint(0.5f, 1f).y; // if this isn't here the tumbleweeds keep spawning right next to the player

        Vector3 pos;
        int zone = Random.Range(0, 3);
        if (zone == 0)      pos = new Vector3(left - edgeMargin,  groundY + Random.Range(0f, 3f), 0);
        else if (zone == 1) pos = new Vector3(right + edgeMargin, groundY + Random.Range(0f, 3f), 0);
        else                pos = new Vector3(Random.Range(left, right), top + edgeMargin, 0);

        Instantiate(tumbleweedPrefab, pos, Quaternion.identity);
    }
}