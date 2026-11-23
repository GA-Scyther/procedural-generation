using System.Collections.Generic;
using UnityEngine;

public class PoissonPreview : MonoBehaviour
{
    public float width = 100f, height = 100f;
    [Range(1f, 20f)] public float radius = 3.5f;
    public int tries = 30, seed = 23;

    private PoissonDisc _poissonDisc;

    List<Vector2> points;

    public bool _auto;

    void OnValidate()            // runs when you change a value in the Inspector
    {
        if (!_auto)
        {
            return;
        }
        _poissonDisc = new PoissonDisc(tries, seed, (int)width, (int)height, radius);


        _poissonDisc.Init();
        _poissonDisc.Generate();
        points =_poissonDisc.GetPoints();
        Debug.Log(points.Count + " points");
    }

    void OnDrawGizmos()
    {
        if (!_auto)
        {
            return;
        }
        if (points == null) return;
        Gizmos.color = Color.cyan;
        foreach (Vector2 p in points)
            Gizmos.DrawSphere(transform.position + new Vector3(p.x, 0, p.y), radius * 0.15f);
    }
}
