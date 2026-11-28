using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindAffected : MonoBehaviour
{
    public float windStrength = 5f;
    public Vector2 windDirection = Vector2.right;

    private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.AddForce(windDirection.normalized * windStrength * Time.deltaTime);
    }
}
