using UnityEngine;
using UnityEngine.SceneManagement;
public class ControleDoMenu : MonoBehaviour

{
    public void IniciarJogo() // 1. chamado pelo botão iniciar no menu
    {
        SceneManager.LoadScene("CenaDeJogo");
    }

    public void SairDoJogo()
    {
        Application.Quit();
        Debug.Log("O jogo fechou!");
    }

    public void ReiniciarPartida()
    {
        SceneManager.LoadScene("CenaDeJogo");
    }
    public void IrParaOMenu()
    {
        SceneManager.LoadScene("MenuInicial");
    }
}
