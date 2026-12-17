using System.Collections;
using System.Collections.Generic;
using Game;
using UnityEngine;

/// <summary>Panneau « Perdu », affiché à 0 vie : boutique si on a assez de gemmes, sinon retour au menu.</summary>
public class GameOverPannel : ShowHidable
{
    [SerializeField] GameObject BackBtn;
    [SerializeField] GameObject ShopBtn;

        public LevelController levelController;


    public  AppController appInstance;

    void Start()
    {
        appInstance = FindObjectOfType<AppController>();
    }
    void Update()
    {
        CheckCanOpenShop();
    }
    public void OpenShop(){
        UIManager.Instance.ShopPannel.Show();
        UIManager.Instance.GameOverPannel.Hide();
    }
    public void Back(){
          levelController.GameOver();
    }

    private void  CheckCanOpenShop(){
        // Un des deux boutons est toujours visible, même sans gemme.
        bool canBuy = appInstance.GEMS >= ShopPannel.CheapestPack;
        BackBtn.SetActive(!canBuy);
        ShopBtn.SetActive(canBuy);
    }
}
