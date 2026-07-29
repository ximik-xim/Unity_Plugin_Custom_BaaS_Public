using UnityEngine;

public abstract class AbsControllerLoginUser : MonoBehaviour
{
    public abstract GetServerRequestData<DataIsContinue> LoginUser(string email, string password);
}