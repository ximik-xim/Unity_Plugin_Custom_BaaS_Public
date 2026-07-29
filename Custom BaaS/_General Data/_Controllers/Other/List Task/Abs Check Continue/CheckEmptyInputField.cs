using System;
using AdvancedInputFieldPlugin;
using UnityEngine;

/// <summary>
/// Проверка на пустую строку в Advanced Input Field
/// </summary>
public class CheckEmptyInputField : AbsCheckContinue
{
   public override bool IsInit => true;
   public override event Action OnInit;

   public override bool IsCompletedLogic => _isCompletedLogic;
   private bool _isCompletedLogic = true;
   public override event Action OnCompletedLogic;
   
   [SerializeField]
   private AbsGetAndSetText _inputField;

   [SerializeField]
   private string _textErrorEmpty = "Ошибка, поле - не заполнено";

   [SerializeField]
   private int _minCountChar = 4;
   
   [SerializeField]
   private string _textErrorMinCountChar = "Ошибка, длина текста в поле - не должна быть меньше 5 символов";
   
   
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

      if (_inputField.GetText() == "")
      {
         data = new DataIsContinue(false, _textErrorEmpty);  
      }
      else if (_inputField.GetText().Length < _minCountChar) 
      {
         data = new DataIsContinue(false, _textErrorMinCountChar);
      }
      else
      {
         data = new DataIsContinue(true);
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
