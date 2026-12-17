using UnityEngine;
using System.Collections.Generic;

public class RoadTrafficManager : MonoBehaviour
{
    public Transform player;
    public float spawnAhead = 85f;
    public float trafficSpeed = 10f;
    float nextSpawn = 25f;
    readonly List<Transform> cars = new List<Transform>();
    readonly Color[] paints = { new Color(1f,.25f,.12f), new Color(1f,.75f,.08f), new Color(.65f,.2f,.9f), new Color(.15f,.85f,.4f) };

    void Update()
    {
        if (!player) return;
        if (player.position.z + spawnAhead > nextSpawn)
        {
            int lane = Random.Range(-1,2);
            var car = ProceduralCar.Create("Traffic", new Vector3(lane*3.3f,.05f,nextSpawn), paints[Random.Range(0,paints.Length)]);
            car.transform.localScale = Vector3.one * .88f;
            cars.Add(car.transform);
            nextSpawn += Random.Range(18f,29f);
        }
        for (int i=cars.Count-1;i>=0;i--)
        {
            if (!cars[i]) { cars.RemoveAt(i); continue; }
            cars[i].position += Vector3.forward * trafficSpeed * Time.deltaTime;
            if (cars[i].position.z < player.position.z - 20f)
            {
                Destroy(cars[i].gameObject); cars.RemoveAt(i);
            }
            if (Vector3.Distance(cars[i].position, player.position) < 2.0f)
            {
                // Simple arcade reset; collision feedback can be expanded in the next pass.
                player.GetComponent<PlayerCarController>().forwardSpeed = 0f;
            }
        }
    }
}
