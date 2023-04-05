using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimatorCallBack : MonoBehaviour
{
    public PlayerManager playerManager;

    public void SpawnCallBack()
    {
        playerManager.IsSpawnCallBack = true;
    }

    public void RollingCallBack()
    {
        playerManager.IsRollingCallBack = !playerManager.IsRollingCallBack;
    }

    public void GotHitCallBack()
    {
        playerManager.IsGotHitCallBack = true;
    }

    public void GettingHitCallBack()
    {
        playerManager.IsGettingHitCallBack = !playerManager.IsGettingHitCallBack;
    }
}
