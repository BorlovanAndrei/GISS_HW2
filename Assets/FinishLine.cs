using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameTimer timerScript;
    public AudioSource sunetFinish;

    void OnTriggerEnter(Collider other)
    {
        if(other.name == "masina")
        {
            Debug.Log("ai trecut linia de sosire");
            timerScript.FinishRace();

            if(sunetFinish != null)
            {
                sunetFinish.Play();
            }
        }
    }
}
