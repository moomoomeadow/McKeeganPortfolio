using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UIElements;


public class jumpingMushroom : MonoBehaviour
{
    // Update is called once per frame
     public void jumpMushroom()
    {
        transform.DOJump(new Vector3(transform.position.x, transform.position.y + 30, transform.position.z), 5.0f, 1, 3.0f, false);     
    }
}
