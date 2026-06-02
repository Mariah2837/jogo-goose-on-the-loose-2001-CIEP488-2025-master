using UnityEngine;

public class ColetarItemFinal : MonoBehaviour
{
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

            //Tocar o audio
            audioSource.PlayOneShot(audioClip);

            //Ocultar o sprite
            GetComponentInChildren<MeshRenderer>().enabled = false;

            CanvasGameMng.Instance.DefinirFimDeJogo();
        }
    }
}
