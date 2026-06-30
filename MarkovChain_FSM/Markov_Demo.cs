using System.Collections;
using UnityEngine;
public class Markov_Demo : MonoBehaviour
{
    FS_Machine fsm=new FS_Machine();
    Markov markov=new Markov();
    void Start()
    {
        StartCoroutine(Cor_Machine());
    }

    IEnumerator Cor_Machine()
    {
        yield return null;
        int x=0;
        while (true)
        {
            x=1-x;
            fsm.DoTransition(x);
            markov.DoTransition(x);

            Debug.Log(fsm.view);
            Debug.Log($"Markov:{markov.view}");
            yield return new WaitForSeconds(0.5f);
        }
    }
}