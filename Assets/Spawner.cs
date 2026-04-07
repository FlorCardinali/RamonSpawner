using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject ramon;
    public Vector2 scaleVariation = new Vector2(0.01f,2.0f);
    public Vector3 areaDeSpawn = new Vector3(5, 5, 5);
    public static event System.Action<int> OnSpawn;

    public void Start()
    {
        IUManager.OnSpawnear += SpawnearRamon;
    }

    public void SpawnearRamon(int numeroRandomONegativo) {

        Vector3 posicionAleatoria = transform.position + new Vector3(
              Random.Range(-areaDeSpawn.x / 2, areaDeSpawn.x / 2),
              areaDeSpawn.y,
              Random.Range(-areaDeSpawn.z / 2, areaDeSpawn.z / 2)
          );

        float randomSize = Random.Range(scaleVariation.x, scaleVariation.y);
        ramon.transform.localScale = new Vector3(randomSize,randomSize,randomSize);

        Instantiate(ramon, posicionAleatoria, Quaternion.identity);
        OnSpawn?.Invoke(numeroRandomONegativo);
    }
}
