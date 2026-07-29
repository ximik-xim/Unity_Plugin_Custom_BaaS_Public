using System;
using UnityEngine;

public class SignOutUserListAction : MonoBehaviour
{
   [SerializeField]
   private AbsUserServerData _absUserServerData;

   [SerializeField]
   private DKOKeyAndTargetAction _dkoListTask;
   
   [SerializeField]
   private LogicListTaskDKO _listTaskDko;
   
   private void Awake()
   {
      _absUserServerData.OnSignOut += OnSignOut;
   }

   private void OnSignOut()
   {
      _listTaskDko.StartAction(_dkoListTask);
   }
}
