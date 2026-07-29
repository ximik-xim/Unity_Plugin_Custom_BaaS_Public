using System;
using UnityEngine;

/// <summary>
/// Наследник этого класса будет сам определять какие данные, откуда выгрузить,
/// Куда их положить и т.д.
/// В итоге он возвращает результат(удалось, не удалось) через callback (после того как данные уже будут установлены)
/// (Пока исп. только для логики SD хран)
/// </summary>
public abstract class AbsLogicControllerLoadDataServer : MonoBehaviour
{
    public abstract bool IsInit { get; }
    public abstract event Action OnInit;
    
    public abstract GetServerRequestData<DataAbsLogicControllerLoadDataServer> StartLoad();
}
