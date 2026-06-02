using UnityEngine;

public class ColetarMoeda : MonoBehaviour
{
    [SerializeField] GameObject efeitoMoeda;

    public AudioClip audioClip;
    private AudioSource audioSource;
    private bool coletou;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider colisao)
    {
        if (colisao.gameObject.tag == "Player" && coletou == false)
        {
            //Definir que coletou 
            coletou = true;

            //Acessar diretamente o incremento de moedas
            CanvasGameMng.PainelTopo.IncrementarMoeda();

            //Instanciar o efeito da moeda
            GameObject novoEfeito = Instantiate(efeitoMoeda);   
            novoEfeito.transform.position = transform.position;

            //Tocar o audio
            audioSource.PlayOneShot(audioClip);

            //Ocultar o sprite
            GetComponentInChildren<MeshRenderer>().enabled = false;

        }
    }
}
