using QFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace KH_Panorama
{
    public class LoadModuleBase : SizeAbleBase
    {
        protected override void Start()
        {
            base.Start();
            interactionType = InteractionType.LoadMode;
        }

        public virtual void Play()
        {
            
        }
    }

}
