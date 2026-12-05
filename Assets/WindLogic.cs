using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindLogic : MonoBehaviour
{
    public PlayerInput PlayerInput;
    public WindAffected PlayerWindAffected;
    private ParticleSystem ParticleSystem;

    // Start is called before the first frame update
    void Start()
    {
        PlayerInput = GameObject.FindWithTag("Player").GetComponent<PlayerInput>();
        PlayerWindAffected = GameObject.FindWithTag("Player").GetComponent<WindAffected>();
        ParticleSystem = GetComponent<ParticleSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        var WindVelocity = ParticleSystem.velocityOverLifetime;
        WindVelocity.x = PlayerWindAffected.windStrength * 0.6f;
    }
}
