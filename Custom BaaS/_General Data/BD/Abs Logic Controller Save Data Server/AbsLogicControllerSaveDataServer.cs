using System;
using UnityEngine;

/// <summary>
/// Наследник этого класса будет сам определять какие данные, куда сохранять,
/// В итоге он возвращает результат(удалось, не удалось) через callback (после того как получу callback об сохранении данных)
/// (Пока исп. только для логики SD хран)
/// </summary>
public abstract class AbsLogicControllerSaveDataServer : MonoBehaviour
{
    public abstract bool IsInit { get; }
    public abstract event Action OnInit;
    
    public abstract GetServerRequestData<DataAbsLogicControllerSaveDataServer> StartSave();
}
