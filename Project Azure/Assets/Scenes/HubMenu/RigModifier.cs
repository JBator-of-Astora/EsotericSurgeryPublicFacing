using UnityEngine;
using UnityEngine.UIElements;
using System;
using Random = UnityEngine.Random;

public class RigModifier : MonoBehaviour
{

    public int rigNumber;

    private static float minUpdateInterval = 2.0f;
    private static float maxUpdateInterval = 4.0f;

    private static int percentageMin = 1;
    private static int percentageMax = 10;

    private static int percentageJumpMin = 1;
    private static int percentageJumpMax = 2;

    private static float ghzMin = 2.0f;
    private static float ghzMax = 5.0f;

    private static float ghzJumpMin = 0.1f;
    private static float ghzJumpMax = 1.0f;

    private static int latencyMin = 5;
    private static int latencyMax = 25;

    private static int latencyJumpMin = 1;
    private static int latencyJumpMax = 1;

    // Current Values
    private int currentPercentage;
    private float currentGhz;
    private int currentLatency;

    private float percentageInterval;
    private float ghzInterval;
    private float latencyInterval;

    // Elements
    private VisualElement rigRoot;

    private Label status;
    private Label cpuInformation;
    private Label latency;

    void Start()
    {

        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        rigRoot = root.Query<VisualElement>("RIG_00" + rigNumber);

        status = rigRoot.Query<Label>("StatusValue");
        cpuInformation = rigRoot.Query<Label>("CPUValue");
        latency = rigRoot.Query<Label>("LatencyValue");

        currentPercentage = Random.Range(percentageMin, percentageMax + 1);
        currentGhz = Random.Range(ghzMin, ghzMax);
        currentLatency = Random.Range(latencyMin, latencyMax);

        update_cpu();
        update_response_time();
    }

    void Update()
    {

        percentageInterval -= Time.deltaTime;
        ghzInterval -= Time.deltaTime;
        latencyInterval -= Time.deltaTime;

        if (percentageInterval < 0)
        {

            currentPercentage += Random.Range(percentageJumpMin, percentageJumpMax + 1) * randomize_negative_or_positive();
            currentPercentage = move_into_bounds(currentPercentage, percentageMin, percentageMax);

            percentageInterval = get_interval();

            update_cpu();
        }

        if (ghzInterval < 0)
        {

            currentGhz += Random.Range(ghzJumpMin, ghzJumpMin) * randomize_negative_or_positive();
            currentGhz = move_into_bounds(currentGhz, ghzMin, ghzMax);

            ghzInterval = get_interval();

            update_cpu();           
        }

        if (latencyInterval < 0)
        {

            currentLatency += Random.Range(latencyJumpMin, latencyJumpMax) * randomize_negative_or_positive();
            currentLatency = move_into_bounds(currentLatency, latencyMin, latencyMax);

            latencyInterval = get_interval();

            update_response_time();
        }
    }

    private void update_cpu()
    {

        cpuInformation.text = currentPercentage + "%, " + currentGhz.ToString("0.0") + " Ghz";
    }

    private void update_response_time()
    {

        latency.text = currentLatency + "ms"; 
    }

    private float get_interval()
    {

        return Random.Range(minUpdateInterval, maxUpdateInterval);
    }

    private int move_into_bounds(int value, int min, int max)
    {

        if (value < min)
        {

            return min;
        }
        else if (max < value)
        {

            return max;
        }

        return value;
    }

    private float move_into_bounds(float value, float min, float max)
    {

        if (value < min)
        {

            return min;
        }
        else if (max < value)
        {

            return max;
        }

        return value;
    }

    private int randomize_negative_or_positive()
    {

        int flag = Random.Range(0, 2);

        if (flag == 0)
        {

            return 1;
        }

        return -1;
    }
}