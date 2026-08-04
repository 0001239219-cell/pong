using UnityEngine;
using TMPro;

public class Vitorias : MonoBehaviour
{
    [SerializeField]
    public TextMeshProUGUI placar;
    public GameObject golEsquerdo;
    public GameObject golDireito;

    public int ptsJ1;
    public int ptsJ2;



    void Start()
    {
        ptsJ1 = 0;
        ptsJ2 = 0;

        placar.text = (ptsJ1 + " x " + ptsJ2);
    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D other)
    {
      if (other.CompareTag("GolEsquerdo"))
        {
            ptsJ2++;
            placar.text = (ptsJ1 + " x " + ptsJ2);
        } 
      if (other.CompareTag("GolDireito"))
        {
            ptsJ1++;
            placar.text = (ptsJ1 + " x " + ptsJ2);
        }






    }

}
