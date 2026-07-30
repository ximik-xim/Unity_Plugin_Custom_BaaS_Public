using UnityEngine;

public abstract class AbsControllerPushMassageMailResetPassword : MonoBehaviour
{
    public abstract GetServerRequestData<DataIsContinue> PushMassageMailResetPassword(string mail);
}
