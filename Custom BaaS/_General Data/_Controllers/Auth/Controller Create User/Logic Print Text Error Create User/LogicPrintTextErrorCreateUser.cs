using System;
using Firebase;
using UnityEngine;

/// <summary>
/// Будет отвечать за вывод ошибок при регистрации
/// </summary>
public class LogicPrintTextErrorCreateUser : MonoBehaviour
{
   [SerializeField]
   private ControllerCreateUser _autch;

   [SerializeField]
   private PrintTextError _printTextError;

   [SerializeField]
   private GameObject _panelError;
   
   private void Awake()
   {
      _autch.OnCompletedCreateUser += OnCreateUser;
   }

   private void OnCreateUser()
   {
      if (_autch.UserIsCreate.IsContinue == false)
      {
         _panelError.SetActive(true);
         _printTextError.PrintTextErrorAuth(_autch.UserIsCreate.TextError);
      }
      else
      {
         _printTextError.ClearText();
         _panelError.SetActive(false);
      }
   }

   private void OnDestroy()
   {
      _autch.OnCompletedCreateUser -= OnCreateUser;
   }
}
