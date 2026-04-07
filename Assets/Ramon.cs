using UnityEngine;

public class Ramon : MonoBehaviour
{
    public TimerMuerte timer;
    public static event System.Action OnRamonAparece;
    public static event System.Action OnRamonDesaparece;
    private bool esInmortal = false;
    private Renderer mirender;

    private void Awake()
    {
        mirender = GetComponent<Renderer>();
        Spawner.OnSpawn += InmortalizarRamon;
    }

    void Start()
    {  
        OnRamonAparece?.Invoke();
        timer.OnDebeMorir += Morir;
        IUManager.OnMuerteInstantanea += Morir;
    }
    private void Morir() {

        if (!esInmortal)
        {
            OnRamonDesaparece?.Invoke();
            Destroy(gameObject);
        }
    }

    private void InmortalizarRamon(int inmortal)
    {

        Spawner.OnSpawn -= InmortalizarRamon;

        if (inmortal > 0)
        {
            int numeroRandom = Random.Range(1, 3);
            if (numeroRandom == inmortal)
            {
                mirender.material.color = Color.red;
                esInmortal = true;
            }
        }
    }

    private void OnDestroy()
    { 
        timer.OnDebeMorir -= Morir;
        IUManager.OnMuerteInstantanea -= Morir;
    }

}
