using NUnit.Framework;
using System.Linq;
using TMPro;
using UnityEngine;

public class IUManager : MonoBehaviour
{
    public GameObject contadorDeRamones;
    private TextMeshProUGUI textoRamones;
    public static event System.Action OnMuerteInstantanea;
    public static event System.Action<int> OnSpawnear;
    private int cantidadDeRamones;
    private int ramonInmortal = 1;


    void Start()
    {
        textoRamones = contadorDeRamones.GetComponent<TextMeshProUGUI>();   
        Ramon.OnRamonAparece += AgregarRamon;
        Ramon.OnRamonDesaparece += QuitarRamon;
    }
    private void AgregarRamon()
    {
        cantidadDeRamones++;
    }
    private void QuitarRamon()
    {
        cantidadDeRamones-- ;
    }

    public void MuerteInstantanea()
    {
        OnMuerteInstantanea?.Invoke();
    }

    public void SpawnearRamon()
    {
        if (ramonInmortal == 5)
        {
            int numeroRandom = Random.Range(1, 3);
            OnSpawnear?.Invoke(numeroRandom);
            ramonInmortal = 0;

        }
        else
        {
            OnSpawnear?.Invoke(-1);
            ramonInmortal++;
        }
    }

    private void Update()
    {
        textoRamones.text = "Ramones: " + cantidadDeRamones.ToString();
    }

    private void OnDestroy()
    {
        Ramon.OnRamonAparece -= AgregarRamon;
        Ramon.OnRamonDesaparece -= QuitarRamon;
    }

}
