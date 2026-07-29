using UnityEngine;

public abstract class AbsControllerCheckMailConfirmation : MonoBehaviour
{
    public abstract GetServerRequestData<DataIsContinue> CheckMailConfirmation();
}
