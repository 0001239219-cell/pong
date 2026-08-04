using UnityEngine;


public class ControladorBola : MonoBehaviour
{
    [Header("Efeitos de som")]
    public AudioClip somGol;
    public AudioClip somRebater1;
    public AudioClip somRebater2;

    private AudioSource caixaDeSom;

    [Header("Ajustes de jogabilidade")]
    public float velocidade = 5f;
    private Rigidbody2D rb;
    private Vector2 posicaoInicial;
    private float velocidadeDeGiro = 2f;

    [Header("Efeitos graficos")]
    public GameObject efeitoFaisca;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        caixaDeSom = GetComponent<AudioSource>();
        posicaoInicial = transform.position;
        launch();
    }

    // Update is called once per frame
    private void launch()
    {
        float x = Random.Range(0, 2) == 0 ? -1 : 1;
        float y = Random.Range(0, 2) == 0 ? -1 : 1;
        rb.linearVelocity = new Vector2(velocidade * x,velocidade * y);

        float direcaoGiro = Random.Range(0, 2) == 0 ? -1f : 1f;
        rb.angularVelocity = velocidadeDeGiro * direcaoGiro;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        float somAleatorio = Random.Range(0,6) == 0 ? -1 : 1;

        if (somAleatorio == -1) //irá tomacar com menos frequencia,  somente se sortear o numero 0
        {
            caixaDeSom.PlayOneShot(somRebater2);
        }
        else
        { 
        caixaDeSom.PlayOneShot(somRebater1);
        }
        
        
        Vector2 novaVelocidade = rb.linearVelocity;
        novaVelocidade *= 1.05f;
        rb.linearVelocity = novaVelocidade;

        GameObject novaFaisca = Instantiate(efeitoFaisca, transform.position, Quaternion.identity);

        Destroy(novaFaisca, 1f);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("GolEsquerdo")|| other.CompareTag("GolDireito"))
        {
            ResetarBola();
            caixaDeSom.PlayOneShot(somGol);
        }
      
    }
    void ResetarBola()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = posicaoInicial;
        Invoke("launch", 1f);

    }


}


