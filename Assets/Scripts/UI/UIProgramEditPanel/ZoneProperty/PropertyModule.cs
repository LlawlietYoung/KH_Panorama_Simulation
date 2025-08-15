using QFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace KH_Panorama
{
    public class PropertyModuleBase : UIElement
    {
        public PropertyLayer PropertyLayer { get; set; }

        public override string ComponentName => throw new System.NotImplementedException();
    }
    public interface IPropertyModule
    {
        public PropertyLayer PropertyLayer { get;}
        public void Open();
        public void Close();
    }
}

