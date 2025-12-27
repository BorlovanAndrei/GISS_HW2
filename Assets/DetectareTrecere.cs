using UnityEngine;

public class DetectareTrecere : MonoBehaviour
{
    private GameTimer scriptScor;
    private bool aPunctat = false; 

    void Start()
    {
        scriptScor = FindFirstObjectByType<GameTimer>();
    }

    public void ReseteazaTrigger()
    {
        aPunctat = false;
    }

    void OnTriggerExit(Collider other)
    {
        if (aPunctat) return;

        ControlMasina masina = other.GetComponent<ControlMasina>();
        if (masina == null)
        {
            masina = other.GetComponentInParent<ControlMasina>();
        }

        if (masina != null)
        {
            if (masina.esteLovita == true)
            {
                return;
            }

            if (scriptScor != null)
            {
                scriptScor.AdaugaPunct();
                aPunctat = true;
            }
        }
    }
}