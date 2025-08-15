using QFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace KH_Panorama
{
    public class Element_Handleable : SizeAbleBase
    {
        protected override void Start()
        {
            base.Start();
            interactionType = InteractionType.Trigger;
        }
        internal virtual void Privew()
        {
            this.Show();
        }
    }
}

