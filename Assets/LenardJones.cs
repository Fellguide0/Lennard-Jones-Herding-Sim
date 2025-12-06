using System;
using UnityEngine;

public class LenardJones : MonoBehaviour
{
    public Transform objetivo;

    [Header("Parámetros Lennard-Jones")]
    public float A = 700f;
    public float B = 250f;
    public float n = 3f;
    public float m = 2f;

    [Header("Control de movimiento")]
    public float minDistance = 1.5f;        // distancia mínima para dejar de acercarse
    public float maxSpeed = 5f;             // velocidad máxima normal
    public float maxSpeedInsideBarn = 2f;   // velocidad máxima dentro del granero

    [Header("Multiplicador global")]
    public float speedMultiplier = 1.0f;    // factor para aumentar o disminuir velocidad general

    private bool isInsideBarn = false;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Este objeto necesita un Rigidbody para funcionar correctamente.");
        }
    }

    void Update()
    {
        if (rb == null || objetivo == null) return;

        // Direccion al jugador pero ignorando la altura (Y)
        Vector3 r = objetivo.position - transform.position;
        r.y = 0; // <-- ignoramos la componente vertical

        float d = r.magnitude / 5f;

        // Fórmula de Lennard-Jones
        float U = -A / Mathf.Pow(d, n) + B / Mathf.Pow(d, m);
        U = Mathf.Clamp(U, -10f, 10f);

        // Si está demasiado cerca, no se sigue acercando
        if (d < minDistance)
            U = 0f;

        // Velocidad reducida dentro del granero
        float currentMaxSpeed = isInsideBarn ? maxSpeedInsideBarn : maxSpeed;

        // Aplicar multiplicador global
        float speed = Mathf.Clamp(U * speedMultiplier, -currentMaxSpeed * speedMultiplier, currentMaxSpeed * speedMultiplier);

        // Dirección de movimiento (solo XZ)
        Vector3 moveDir = r.normalized * speed * Time.deltaTime;

        // Movimiento con Rigidbody (respetando colisiones)
        rb.MovePosition(transform.position + moveDir);

        // Rotación solo en XZ
        if (r.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(r, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 0.2f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Barn"))
            isInsideBarn = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Barn"))
            isInsideBarn = false;
    }
}
