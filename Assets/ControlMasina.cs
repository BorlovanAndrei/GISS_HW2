using UnityEngine;

public class ControlMasina : MonoBehaviour
{
    public float viteza = 10f;
    public float rotire = 100f;
    public float fortaSarituri = 5f;
    public float putereRicoseu = 10f;
    public GameTimer scriptScor;

    private Vector3 pozitieStart;
    private Quaternion rotatieStart;
    private Rigidbody rb;
    private bool estePePamant = true;

    public bool esteLovita = false;

    void Start()
    {
        pozitieStart = transform.position;
        rotatieStart = transform.rotation;
        rb = GetComponent<Rigidbody>();
        rb.mass = 0.5f;
    }

    void Update()
    {
        if (esteLovita) return;

        float miscare = Input.GetAxis("Vertical") * viteza * Time.deltaTime;
        float rotatie = Input.GetAxis("Horizontal") * rotire * Time.deltaTime;

        transform.Translate(0, 0, miscare);
        transform.Rotate(0, rotatie, 0);

        if (Input.GetKeyDown(KeyCode.Space) && estePePamant)
        {
            Sari();
        }
    }

    void Sari()
    {
        rb.AddForce(Vector3.up * fortaSarituri, ForceMode.Impulse);
        estePePamant = false;
    }

    void OnCollisionEnter(Collision lovitura)
    {
        if (lovitura.gameObject.name == "Plane" || lovitura.gameObject.name.Contains("drum"))
        {
            estePePamant = true;
        }

        if (lovitura.gameObject.name == "Iarba" || lovitura.gameObject.CompareTag("Obstacol"))
        {
            esteLovita = true;
            Reseteaza();
        }

        if (lovitura.gameObject.CompareTag("Bumper"))
        {
            if (scriptScor != null) scriptScor.AdaugaPunct();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.AddForce(-transform.forward * putereRicoseu, ForceMode.Impulse);
            }
        }
    }

    void Reseteaza()
    {
        Debug.Log("Resetare...");
        transform.position = pozitieStart;
        transform.rotation = rotatieStart;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        estePePamant = true;

        scriptScor.ResetScore();

        
        DetectareTrecere[] toateObstacolele = FindObjectsByType<DetectareTrecere>(FindObjectsSortMode.None);

        foreach (DetectareTrecere obstacol in toateObstacolele)
        {
            obstacol.ReseteazaTrigger();
        }

        Invoke("ReactiveazaMasina", 0.2f);
    }

    void ReactiveazaMasina()
    {
        esteLovita = false;
    }
}