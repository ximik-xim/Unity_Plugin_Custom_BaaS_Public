
using UnityEngine;

public abstract class AbsControllerCreateUser : MonoBehaviour
{
    public abstract GetServerRequestData<DataIsContinue> CreateUser(string email, string password);
}
