using AtomicCrush;
using Game;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Point d'entrée d'un niveau : lance son déroulement et gère les changements de scène.</summary>
public class LevelController : MonoBehaviour
{
    // Anciens textes de la scène, remplacés par l'interface de LevelFlow.
    public Text rightText;
    public Text leftText;
    public Text restartText;
    public Text gameOverText;
    public Text collisionText;
    public Text repositoryText;
    public Text successText;
    public Text gatherHintText;
    public Text lifesText;
    public Text gemsText;

    public AppController appInstance;

    void Start()
    {
        appInstance = FindFirstObjectByType<AppController>();
        if (appInstance == null)
        {
            // Niveau lancé directement dans l'éditeur : on passe par la scène de départ.
            SceneManager.LoadScene(0);
            return;
        }

        HideOldInterface();
        var reaction = Reactions.ForScene(SceneManager.GetActiveScene().name);
        gameObject.AddComponent<LevelFlow>().Begin(this, appInstance, reaction);
    }

    void HideOldInterface()
    {
        foreach (var text in new[] { rightText, leftText, restartText, gameOverText, collisionText, repositoryText, successText, gatherHintText, lifesText, gemsText })
            if (text != null) text.gameObject.SetActive(false);
        foreach (var button in lifesText.canvas.GetComponentsInChildren<Button>()) button.gameObject.SetActive(false);
    }

    public void PlayBackgroundMusic() => GetComponent<AudioSource>().Play();

    public void StopBackgroundMusic() => GetComponent<AudioSource>().Stop();

    /// <summary>Temps écoulé : on perd une vie, puis on propose de recommencer ou la boutique.</summary>
    public void LoseLife()
    {
        appInstance.ReduceLifes();
        if (appInstance.GetRemainingLifes() > 0) UIManager.Instance.RevivalPannel.Show();
        else UIManager.Instance.GameOverPannel.Show();
    }

    /// <summary>Retour au menu. Le jeu est éducatif : on peut toujours rejouer, avec 3 vies.</summary>
    public void GameOver()
    {
        if (appInstance.LIFES <= 0) appInstance.LIFES = 3;
        SceneManager.LoadScene(1);
    }

    public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    public void NextLevel()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
        {
            appInstance.ACTUAL_LEVEL = next - 1;
            SceneManager.LoadScene(next);
        }
        else
        {
            // Dernier niveau réussi : on revient au menu, prêt à recommencer depuis le début.
            appInstance.ACTUAL_LEVEL = 1;
            SceneManager.LoadScene(1);
        }
    }

    /// <summary>Ancien bouton de la scène ; la collecte est maintenant dans LevelFlow.</summary>
    public void CollectMols() { }
}
