using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;

public class Ecosistema2 : MonoBehaviour
{
    public int cantPlantas = 120;
    public int actualPlantas;
    public int cantHerbivoros = 40;
    public int actualHerbivoros;
    public int cantCarnivoros = 12;
    public int actualCarnivoros;

    public float crecimiento = 0.3f;
    public float alimentoHerbivoros = 0.05f;
    public float eficienciaHerbivoros = 0.02f;
    public float mortalidadHerbivoros = 0.1f;
    public float alimentoCarnivoros = 0.02f;
    public float eficienciaCarnivoros = 0.01f;
    public float mortalidadCarnivoros = 0.1f;

    private float timer = 0;
    private int iteration = 0;
    public float secondsPerIteration = 1f;

    public GameObject plantasPrefab;
    public GameObject herbivorosPrefab;
    public GameObject carnivorosPrefab;
    public Transform praderaArea;
    public List<GameObject> plantasObjects = new List<GameObject>();
    public List<GameObject> herbivorosObjects = new List<GameObject>();
    public List<GameObject> carnivorosObjects = new List<GameObject>();

    void Start()
    {
        crecimiento = 0.3f;
        alimentoHerbivoros = 0.05f;
        eficienciaHerbivoros = 0.02f;
        mortalidadHerbivoros = 0.1f;
        alimentoCarnivoros = 0.02f;
        eficienciaCarnivoros = 0.01f;
        mortalidadCarnivoros = 0.1f;

        actualPlantas = cantPlantas;
        actualHerbivoros = cantHerbivoros;
        actualCarnivoros = cantCarnivoros;
        DrawPradera();
    }

    
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= secondsPerIteration)
        {
            timer = 0;
            Simulate();
        }
    }

    void Simulate()
    {
        if (actualPlantas <= 0 || actualHerbivoros <= 0 || actualCarnivoros <= 0)
        {
            actualPlantas = 0;
            actualHerbivoros = 0;
            actualCarnivoros = 0;
            Debug.Log("Extinción en Iteración " + iteration);
            ClearPradera();
            return;
        }

        iteration++;

        actualPlantas = Mathf.Max(0, (int)(actualPlantas + crecimiento * actualPlantas - (alimentoHerbivoros * actualHerbivoros)));

        actualHerbivoros = Mathf.Max(0, (int)(actualHerbivoros + (eficienciaHerbivoros * alimentoHerbivoros * actualHerbivoros)
                                              - (mortalidadHerbivoros * actualHerbivoros)
                                              - (alimentoCarnivoros * actualCarnivoros)));

        actualCarnivoros = Mathf.Max(0, (int)(actualCarnivoros + (eficienciaCarnivoros * alimentoCarnivoros * actualCarnivoros)
                                              - (mortalidadCarnivoros * actualCarnivoros)));

        if (actualPlantas <= 0 || actualHerbivoros <= 0 || actualCarnivoros <= 0)
        {
            actualPlantas = 0;
            actualHerbivoros = 0;
            actualCarnivoros = 0;
        }

        Debug.Log("Iteración " + iteration + ": "
                  + actualPlantas + " Plantas, "
                  + actualHerbivoros + " Herbívoros y "
                  + actualCarnivoros + " Carnívoros");

        ClearPradera();
        DrawPradera();
    }



    void DrawPradera()
    {
        // Dibujar plantas
        for (int i = 0; i < actualPlantas; i++)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(-praderaArea.localScale.x / 2f, praderaArea.localScale.x / 2f),
                Random.Range(-praderaArea.localScale.y / 2f, praderaArea.localScale.y / 2f),
                0);

            Vector3 worldPos = praderaArea.position + randomPos;

            GameObject planta = Instantiate(plantasPrefab, worldPos, Quaternion.identity);
            plantasObjects.Add(planta);
        }

        // Dibujar herbívoros
        for (int i = 0; i < actualHerbivoros; i++)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(-praderaArea.localScale.x / 2f, praderaArea.localScale.x / 2f),
                Random.Range(-praderaArea.localScale.y / 2f, praderaArea.localScale.y / 2f),
                0);

            Vector3 worldPos = praderaArea.position + randomPos;

            GameObject herbivoro = Instantiate(herbivorosPrefab, worldPos, Quaternion.identity);
            herbivorosObjects.Add(herbivoro);
        }

        // Dibujar carnívoros
        for (int i = 0; i < actualCarnivoros; i++)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(-praderaArea.localScale.x / 2f, praderaArea.localScale.x / 2f),
                Random.Range(-praderaArea.localScale.y / 2f, praderaArea.localScale.y / 2f),
                0);

            Vector3 worldPos = praderaArea.position + randomPos;

            GameObject carnivoro = Instantiate(carnivorosPrefab, worldPos, Quaternion.identity);
            carnivorosObjects.Add(carnivoro);
        }
    }

    void ClearPradera()
    {
        foreach (GameObject planta in plantasObjects)
        {
            Destroy(planta);
        }
        foreach (GameObject herbivoro in herbivorosObjects)
        {
            Destroy(herbivoro);
        }
        foreach (GameObject carnivoro in carnivorosObjects)
        {
            Destroy(carnivoro);
        }

        plantasObjects.Clear();
        herbivorosObjects.Clear();
        carnivorosObjects.Clear();
    }
}
