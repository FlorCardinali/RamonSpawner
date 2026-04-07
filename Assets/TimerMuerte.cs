using UnityEngine;

public class TimerMuerte : MonoBehaviour
{
    public float tiempoParaDestruccion = 5f;
    public event System.Action OnDebeMorir;
    private float tiempoInicial = 0f;
    private bool muerto = false;
    void OnEnable()
    {
        tiempoInicial = Time.time;
    }

    void Update()
    {
        if (Time.time >= tiempoInicial + tiempoParaDestruccion && !muerto) {
            muerto = true;
            Morirse();
        }
    }
    private void Morirse()
    {
        OnDebeMorir?.Invoke();
    }
}
