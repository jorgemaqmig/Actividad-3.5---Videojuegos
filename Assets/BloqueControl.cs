using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloqueControl : MonoBehaviour
{
    public float numeroDecimal;
    public char caracter;
    public float tiempoEntreFotogramas, fotogramasPorSegundo;
    public MeshRenderer meshRenderer;
    [SerializeField] private string cadenaDeTexto;
    [SerializeField] bool valorLogico;
    // Start is called before the first frame update
    void Start()
    {
        Vector3 nuevaPosicion;
        meshRenderer.material.color = Color.blue;
    }

    // Update is called once per frame
    void Update()
    {
        tiempoEntreFotogramas = Time.deltaTime;
        fotogramasPorSegundo = 1 / tiempoEntreFotogramas;
        transform.position += Vector3.right * Time.deltaTime;

    }
    private void OnApplicationQuit()
    {
        Debug.Log("Juego terminado");
    }
}
