using System;
using AdvancedInputFieldPlugin;
using UnityEngine;

/// <summary>
/// Проверяет совподают ли поля паролей
/// </summary>
public class CheckContinuePasswordInputField : AbsCheckContinue
{
   public override bool IsInit => true;
   public override event Action OnInit;

   public override bool IsCompletedLogic => _isCompletedLogic;
   private bool _isCompletedLogic = true;
   public override event Action OnCompletedLogic;
   
   [SerializeField]
   private AbsGetAndSetText _inputFieldPas;
   
   [SerializeField]
   private AbsGetAndSetText _inputFieldPas2;

   public override GetServerRequestData<DataIsContinue> LastCallback => _lastCallback;
   private GetServerRequestData<DataIsContinue> _lastCallback;

   public override GetServerRequestData<DataIsContinue> CheckContinue(DKOKeyAndTargetAction dataDKO)
   {
      CallbackRequestDataWrapperT<DataIsContinue> _wrapperCallbackData = new CallbackRequestDataWrapperT<DataIsContinue>(0);

      DataIsContinue data = CheckIf();
      
      _lastCallback = _wrapperCallbackData.DataGet;
      //Нужно, что бы при вызове Callbak задача закончилась(если BreakCheck не прелитит раньше)
      _wrapperCallbackData.DataGet.OnGetDataCompleted += OnCompleted;

      _wrapperCallbackData.Data.StatusServer = StatusCallBackServer.Ok;
      _wrapperCallbackData.Data.GetData = data;

      _wrapperCallbackData.Data.IsGetDataCompleted = true;
      _wrapperCallbackData.Data.Invoke();
      
      
      return _wrapperCallbackData.DataGet;
   }

   private DataIsContinue CheckIf()
   {
      DataIsContinue data;

      if (_inputFieldPas.GetText() == "" && _inputFieldPas2.GetText() == "")
      {
         data = new DataIsContinue(false, "Ошибка, поля паролей пустые");  
      }
      else if (_inputFieldPas.GetText() == _inputFieldPas2.GetText())
      {
         data = new DataIsContinue(true);
      }
      else
      {
         data = new DataIsContinue(false, "Ошибка, пароли в полях не совпадают");   
      }

      return data;
   }

   private void OnCompleted()
   {
      Completed();
   }
   
   private void Completed()
   {
      _isCompletedLogic = true;
      OnCompletedLogic?.Invoke();
   }
   
   /// <summary>
   /// Прерываем выполнение
   /// </summary>
   public override void BreakCheck()
   {
      _lastCallback.OnGetDataCompleted -= OnCompleted;
      Completed();
   }
}
