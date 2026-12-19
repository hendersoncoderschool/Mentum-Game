using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindLogic : MonoBehaviour
{
    public PlayerInput PlayerInput;
    public WindAffected PlayerWindAffected;
    private ParticleSystem ParticleSystem;
    //private float elapsedtime;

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
        WindVelocity.x = PlayerWindAffected.windStrength * 0.5f;
        var WindRate = ParticleSystem.emission.rateOverTime;
        WindRate = PlayerWindAffected.windStrength;
        var WindMain = ParticleSystem.main;
        WindMain.startLifetime = 1/(PlayerWindAffected.windStrength/400);
        WindMain.startSizeX = new ParticleSystem.MinMaxCurve(0.5f, PlayerWindAffected.windStrength/50);
        //WindMain.startSizeMultiplier = 2;
        //WindMain.startSizeX.constantMax = 5;
        //WindMain.startSizeX.constantMin = 5;
        print (WindMain.startSizeX.constantMin);
        print(WindMain.startSizeX.constantMax);
        //elapsedtime += Time.deltaTime;
        //WindLifetime.startLifetime = elapsedtime;

        //1/(PlayerWindAffected.windStrength / 200);
    }
}
