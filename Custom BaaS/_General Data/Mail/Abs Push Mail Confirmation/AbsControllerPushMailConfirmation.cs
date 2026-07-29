using UnityEngine;

public abstract class AbsControllerPushMailConfirmation : MonoBehaviour
{
    public abstract GetServerRequestData<DataIsContinue> PushMailConfirmation();
}
