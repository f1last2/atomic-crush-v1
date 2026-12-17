using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Panneau « Raté ! », affiché quand il reste une vie : réessayer ou revenir au menu.</summary>
public class RevivalPannel : ShowHidable
{
        public LevelController levelController;

    public void Restart(){
         levelController.Restart();
    }

    public void Back(){
          levelController.GameOver();
    }
}
